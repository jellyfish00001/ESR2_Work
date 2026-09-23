using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Minio.Exceptions;
using Volo.Abp.Domain.Services;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    public class MinioPathMigrationDomainService : DomainService, IMinioPathMigrationDomainService
    {
        private static readonly string[] CandidateAreas = { "CN", "TW" };
        private const string LegacyTargetPrefix = "202605/202606_before/";
        private const string LegacyPathPattern = @"^\d{6}/";

        private readonly IBDInvoiceFolderRepository _bdInvoiceFolderRepository;
        private readonly ICashFileRepository _cashFileRepository;
        private readonly IMinioRepository _minioRepository;
        private readonly ILogger<MinioPathMigrationDomainService> _logger;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public MinioPathMigrationDomainService(
            IBDInvoiceFolderRepository bdInvoiceFolderRepository,
            ICashFileRepository cashFileRepository,
            IMinioRepository minioRepository,
            ILogger<MinioPathMigrationDomainService> logger,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _bdInvoiceFolderRepository = bdInvoiceFolderRepository;
            _cashFileRepository = cashFileRepository;
            _minioRepository = minioRepository;
            _logger = logger;
            _unitOfWorkManager = unitOfWorkManager;
        }

        [UnitOfWork(isTransactional: false)]
        public async Task<Result<string>> RepairLegacyFilePathsAsync()
        {
            var summary = new List<string>();
            var updatedCount = 0;
            var skippedCount = 0;
            var failedCount = 0;

            var bdResult = await RepairBdInvoiceFolderAsync();
            updatedCount += bdResult.UpdatedCount;
            skippedCount += bdResult.SkippedCount;
            failedCount += bdResult.FailedCount;
            summary.AddRange(bdResult.Messages);

            var cashResult = await RepairCashFileAsync();
            updatedCount += cashResult.UpdatedCount;
            skippedCount += cashResult.SkippedCount;
            failedCount += cashResult.FailedCount;
            summary.AddRange(cashResult.Messages);

            return new Result<string>
            {
                status = failedCount > 0 ? 2 : 1,
                message = failedCount > 0
                    ? $"Minio path repair finished with {failedCount} failure(s)."
                    : "Minio path repair finished successfully.",
                data = $"updated={updatedCount}; skipped={skippedCount}; failed={failedCount}" +
                       (summary.Count > 0 ? $"\n{string.Join("\n", summary)}" : string.Empty)
            };
        }

        private async Task<RepairResult> RepairBdInvoiceFolderAsync()
        {
            var items = await (await _bdInvoiceFolderRepository.WithDetailsAsync())
                .AsNoTracking()
                .ToListAsync();

            items = items
                .Where(x => !string.IsNullOrWhiteSpace(x.filepath) && IsLegacyPath(x.filepath))
                .ToList();

            var result = new RepairResult();

            foreach (var item in items)
            {
                var repair = await RepairObjectAsync(item.filepath, LegacyTargetPrefix);
                if (!repair.IsSuccess)
                {
                    await AppendMissingRecordAsync("bd_invoice_folder", item.Id.ToString(), item.filepath, repair.Message);
                    result.SkippedCount++;
                    continue;
                }

                if (!string.Equals(item.filepath, repair.NewPath, StringComparison.Ordinal))
                {
                    var committedAt = DateTime.Now;
                    await ExecuteImmediateUpdateAsync(async () =>
                    {
                        item.filepath = repair.NewPath;
                        item.mdate = committedAt;
                        item.muser = "system";
                        await _bdInvoiceFolderRepository.UpdateAsync(item, true);
                    });
                    _logger.LogInformation("Immediate DB commit done. Table={Table}, Id={Id}, Path={Path}, CommittedAt={CommittedAt}",
                        "bd_invoice_folder", item.Id, item.filepath, committedAt);
                    result.UpdatedCount++;
                }
                else
                {
                    result.SkippedCount++;
                }
            }

            return result;
        }

        private async Task<RepairResult> RepairCashFileAsync()
        {
            var items = await (await _cashFileRepository.WithDetailsAsync())
                .AsNoTracking()
                .ToListAsync();

            items = items
                .Where(x => !string.IsNullOrWhiteSpace(x.path) && IsLegacyPath(x.path))
                .ToList();

            var result = new RepairResult();

            foreach (var item in items)
            {
                var repair = await RepairObjectAsync(item.path, LegacyTargetPrefix);
                if (!repair.IsSuccess)
                {
                    await AppendMissingRecordAsync("cash_file", item.Id.ToString(), item.path, repair.Message);
                    result.SkippedCount++;
                    continue;
                }

                if (!string.Equals(item.path, repair.NewPath, StringComparison.Ordinal))
                {
                    var committedAt = DateTime.Now;
                    await ExecuteImmediateUpdateAsync(async () =>
                    {
                        item.path = repair.NewPath;
                        item.mdate = committedAt;
                        item.muser = "system";
                        await _cashFileRepository.UpdateAsync(item, true);
                    });
                    _logger.LogInformation("Immediate DB commit done. Table={Table}, Id={Id}, Path={Path}, CommittedAt={CommittedAt}",
                        "cash_file", item.Id, item.path, committedAt);
                    result.UpdatedCount++;
                }
                else
                {
                    result.SkippedCount++;
                }
            }

            return result;
        }

        private async Task<RepairOutcome> RepairObjectAsync(string sourceObjectName, string prefix)
        {
            var sourceCandidates = BuildSourceCandidates(sourceObjectName);
            if (sourceCandidates.Count == 0)
            {
                return RepairOutcome.Fail("source path is empty");
            }

            var normalizedSource = sourceCandidates[0];
            var canonicalSource = sourceCandidates[sourceCandidates.Count - 1];

            if (canonicalSource.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return RepairOutcome.Success(canonicalSource, string.Empty);
            }

            var targetObjectName = NormalizeObjectName($"{prefix}{canonicalSource}", collapseDuplicateSeparators: true);

            foreach (var area in CandidateAreas)
            {
                string sourceForCopy = null;
                foreach (var candidate in sourceCandidates)
                {
                    if (await ObjectExistsAsync(candidate, area))
                    {
                        sourceForCopy = candidate;
                        break;
                    }
                }

                if (string.IsNullOrWhiteSpace(sourceForCopy))
                {
                    continue;
                }

                if (!await ObjectExistsAsync(targetObjectName, area))
                {
                    try
                    {
                        await _minioRepository.CopyObjectAsync(sourceForCopy, targetObjectName, area);
                        _logger.LogInformation("MinIO object copied. Area={Area}, Source={Source}, Target={Target}", area, sourceForCopy, targetObjectName);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "MinIO copy failed. Area={Area}, Source={Source}, Target={Target}", area, sourceForCopy, targetObjectName);
                        continue;
                    }
                }

                return RepairOutcome.Success(targetObjectName, area);
            }

            foreach (var area in CandidateAreas)
            {
                if (await ObjectExistsAsync(targetObjectName, area))
                {
                    return RepairOutcome.Success(targetObjectName, area);
                }
            }

            return RepairOutcome.Fail($"object not found in any MinIO area: {normalizedSource}");
        }

        private async Task<bool> ObjectExistsAsync(string objectName, string area)
        {
            try
            {
                await _minioRepository.StatObjectAsync(objectName, area);
                return true;
            }
            catch (ObjectNotFoundException)
            {
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MinIO stat failed. Area={Area}, Object={Object}", area, objectName);
                return false;
            }
        }

        private static bool IsLegacyPath(string path)
        {
            return !Regex.IsMatch(path, LegacyPathPattern);
        }

        private static List<string> BuildSourceCandidates(string objectName)
        {
            var candidates = new List<string>();

            var normalized = NormalizeObjectName(objectName, collapseDuplicateSeparators: false);
            if (!string.IsNullOrWhiteSpace(normalized))
            {
                candidates.Add(normalized);
            }

            var canonical = NormalizeObjectName(objectName, collapseDuplicateSeparators: true);
            if (!string.IsNullOrWhiteSpace(canonical) && !candidates.Contains(canonical, StringComparer.Ordinal))
            {
                candidates.Add(canonical);
            }

            return candidates;
        }

        private static string NormalizeObjectName(string objectName, bool collapseDuplicateSeparators = false)
        {
            var normalized = objectName?.Trim().Replace('\\', '/').TrimStart('/');
            if (string.IsNullOrWhiteSpace(normalized) || !collapseDuplicateSeparators)
            {
                return normalized;
            }

            return Regex.Replace(normalized, "/{2,}", "/");
        }

        private async Task ExecuteImmediateUpdateAsync(Func<Task> updateAction)
        {
            using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
            {
                await updateAction();
                await uow.CompleteAsync();
            }
        }

        private static async Task AppendMissingRecordAsync(string tableName, string id, string sourcePath, string message)
        {
            var recordFilePath = Path.Combine(AppContext.BaseDirectory, "MinioPathRepairMissingIds.txt");
            var directory = Path.GetDirectoryName(recordFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var line = $"{DateTime.Now:O}\t{tableName}\t{id}\t{sourcePath}\t{message}{Environment.NewLine}";
            await File.AppendAllTextAsync(recordFilePath, line);
        }

        private sealed class RepairResult
        {
            public int UpdatedCount { get; set; }
            public int SkippedCount { get; set; }
            public int FailedCount { get; set; }
            public List<string> Messages { get; } = new List<string>();
        }

        private sealed class RepairOutcome
        {
            public bool IsSuccess { get; private set; }
            public string NewPath { get; private set; }
            public string Message { get; private set; }

            public static RepairOutcome Success(string newPath, string message)
            {
                return new RepairOutcome
                {
                    IsSuccess = true,
                    NewPath = newPath,
                    Message = message
                };
            }

            public static RepairOutcome Fail(string message)
            {
                return new RepairOutcome
                {
                    IsSuccess = false,
                    Message = message
                };
            }
        }
    }
}