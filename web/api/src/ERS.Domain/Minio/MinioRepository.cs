﻿using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IRepositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel;
using Minio.Exceptions;
using Serilog.Core;
using Volo.Abp.DependencyInjection;

namespace ERS.Minio
{
    public class MinioRepository : IMinioRepository, IScopedDependency
    {
        private string _endpoint { get; set; }
        private string _accessKey { get; set; }
        private string _secretKey { get; set; }
        private bool _isSSL { get; set; }
        private string _bucketName { get; set; }

        private readonly IConfiguration _configuration;
        private readonly IAppConfigRepository _appConfigRepository;
        private readonly ILogger _logger;

        private MinioClient _minio;

        // Cache bucket existence per endpoint+bucket to avoid remote check on every upload.
        private readonly ConcurrentDictionary<string, bool> _bucketExistsCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _bucketExistsLocks = new(StringComparer.OrdinalIgnoreCase);
        private readonly SemaphoreSlim _cnAreaGate = new SemaphoreSlim(1, 1);
        private string _cnAreaCached;
        public MinioRepository(
            IConfiguration configuration,
            ILogger<MinioRepository> logger,
            IAppConfigRepository appConfigRepository)
        {
            _configuration = configuration;
            _logger = logger;
            _appConfigRepository = appConfigRepository;
        }

        private async Task<string> GetCnAreaAsync()
        {
            if (!string.IsNullOrWhiteSpace(_cnAreaCached))
            {
                return _cnAreaCached;
            }

            await _cnAreaGate.WaitAsync();
            try
            {
                if (!string.IsNullOrWhiteSpace(_cnAreaCached))
                {
                    return _cnAreaCached;
                }

                AppConfig appConfig = await _appConfigRepository.GetValue("CNArea");
                _cnAreaCached = appConfig?.value ?? string.Empty;
                return _cnAreaCached;
            }
            finally
            {
                _cnAreaGate.Release();
            }
        }
        public async Task MakeBucketAsync(string bucketName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            await _minio.MakeBucketAsync(bucketName);
        }

        public async Task<bool> BucketExistsAsync(string bucketName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            return await _minio.BucketExistsAsync(bucketName);
        }

        public async Task RemoveBucketAsync(string bucketName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            await _minio.RemoveBucketAsync(bucketName);
        }

        public async Task RemoveObjectAsync(string objectName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            await _minio.RemoveObjectAsync(_bucketName, objectName);
        }

        public async Task<MemoryStream> GetObjectAsync(string objectName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            var ms = new MemoryStream();
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(600));
            try
            {
                await _minio.GetObjectAsync(_bucketName, objectName, stream =>
                {
                    stream.CopyTo(ms);
                    ms.Position = 0;
                }, null, timeoutCts.Token);
            }
            catch (ConnectionException ex)
            {
                await LogMinioNetworkErrorAsync("GetObject", area, ex);
                throw;
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                _logger.LogInformation("MinIO 下載逾時（600 秒）：{ObjectName}", objectName);
                throw new TimeoutException($"MinIO 下載逾時（600 秒）：{objectName}");
            }
            return ms;
        }

        public async Task CopyObjectAsync(string srcObjectName, string destObjectName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            await EnsureBucketExistsAsync();
            await _minio.CopyObjectAsync(_bucketName, srcObjectName, _bucketName, destObjectName);
        }

        public async Task PutObjectAsync(string objectName, Stream data, string contentType, string area)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            contentType = ResolveUploadContentType(objectName, data, contentType);

            // 0KB 檔案不存儲
            if (data.CanSeek && data.Length == 0)
            {
                _logger.LogInformation("Skip MinIO storage for 0KB file. Area={Area}, Object={Object}", area, objectName);
                throw new ArgumentNullException($"Refuse uploading empty object. Object={objectName}, Area={area}");
            }
            this._minio = await CreateNewMinioClient(area);
            bool found = await this._minio.BucketExistsAsync(this._bucketName);
            if (!found)
            {
                await this._minio.MakeBucketAsync(this._bucketName);
            }
            try
            {
                await this._minio.PutObjectAsync(this._bucketName, objectName, data, data.Length, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "MinIO PutObject failed. Area={Area}, Object={Object}, Endpoint={Endpoint}, Bucket={Bucket}",
                    area, objectName, _endpoint, _bucketName);
                throw new Exception($"{objectName} throw error :{ex.StackTrace}");
            }


        }

        public async Task PutObjectAsync(string objectName, string filePath, string contentType, string area)
        {
            contentType = ResolveUploadContentType(objectName, null, contentType, filePath);

            _minio = await CreateNewMinioClient(area);
            await EnsureBucketExistsAsync();

            try
            {
                await ExecuteWithRetryAsync(
                    () => _minio.PutObjectAsync(_bucketName, objectName, filePath, contentType),
                    "PutObject",
                    area
                );
            }
            catch (ConnectionException ex)
            {
                await LogMinioNetworkErrorAsync("PutObject", area, ex);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MinIO PutObject failed. Area={Area}, Object={Object}, Endpoint={Endpoint}",
                    area, objectName, _endpoint);
                throw;
            }
        }

        public async Task<ObjectStat> StatObjectAsync(string objectName, string area)
        {
            _minio = await CreateNewMinioClient(area);
            return await _minio.StatObjectAsync(_bucketName, objectName);
        }

        public async Task<string> PresignedGetObjectAsync(string objectName, string area, int expiresInt = 3 * 24 * 60 * 60)
        {
            var fallbackArea = string.Equals(area, "CN", StringComparison.OrdinalIgnoreCase) ? "TW" : "CN";

            foreach (var targetArea in new[] { area, fallbackArea }.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var minio = await CreateNewMinioClient(targetArea);
                _minio = minio; // keep current context for EnsureBucketExistsAsync/diagnostic log

                try
                {

                    // Verify object exists in this area first.
                    await ExecuteWithRetryAsync(
                        () => minio.StatObjectAsync(_bucketName, objectName),
                        "StatObject",
                        targetArea
                    );

                    var signTask = minio.PresignedGetObjectAsync(_bucketName, objectName, expiresInt);
                    var completed = await Task.WhenAny(signTask, Task.Delay(TimeSpan.FromSeconds(20)));
                    if (completed != signTask)
                    {
                        throw new TimeoutException($"MinIO presign timeout. area={targetArea}, object={objectName}");
                    }

                    return await signTask;
                }
                catch (ObjectNotFoundException)
                {
                    continue;
                }
                catch (ConnectionException ex)
                {
                    await LogMinioNetworkErrorAsync("PresignedGetObject", targetArea, ex);
                    continue;
                }
                catch (TimeoutException ex)
                {
                    await LogMinioNetworkErrorAsync("PresignedGetObject", targetArea, ex);
                    continue;
                }
            }

            return string.Empty;
        }

        public async Task DeleteFiles(string area, string objectPrefix = null, bool recursive = true)
        {
            _minio = await CreateNewMinioClient(area);
            IObservable<Item> observable = _minio.ListObjectsAsync(_bucketName, objectPrefix, recursive);
            IDisposable subscription = observable.Subscribe(
                item =>
                {
                    Console.WriteLine("OnNext: {0}", item.Key);
                    Task.Run(() =>
                    {
                        _minio.RemoveObjectAsync(_bucketName, item.Key);
                    }).Wait();
                },
                ex => Console.WriteLine("OnError: {0}", ex.Message),
                () => Console.WriteLine("OnComplete: {0}"));
        }

        private async Task<MinioClient> CreateNewMinioClient(string area)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            string cnArea = await GetCnAreaAsync();
            _logger.LogInformation("CNArea: {CNArea}", cnArea);

            if (!string.IsNullOrWhiteSpace(cnArea)
                && cnArea.Contains(area ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            {
                _bucketName = _configuration.GetSection("MinioSettings:bucketName").Value;
                _endpoint = _configuration.GetSection("MinioSettings:endpoint").Value;
                _accessKey = _configuration.GetSection("MinioSettings:accessKey").Value;
                _secretKey = _configuration.GetSection("MinioSettings:secretKey").Value;
                _isSSL = Convert.ToBoolean(_configuration.GetSection("MinioSettings:isSSL").Value);
            }
            else
            {
                _bucketName = _configuration.GetSection("TWMinioSettings:bucketName").Value;
                _endpoint = _configuration.GetSection("TWMinioSettings:endpoint").Value;
                _accessKey = _configuration.GetSection("TWMinioSettings:accessKey").Value;
                _secretKey = _configuration.GetSection("TWMinioSettings:secretKey").Value;
                _isSSL = Convert.ToBoolean(_configuration.GetSection("TWMinioSettings:isSSL").Value);
            }
            _logger.LogInformation("MinIO config loaded. Endpoint={Endpoint}, IsSSL={IsSSL}, Bucket={Bucket}",
                _endpoint, _isSSL, _bucketName);

            if (_isSSL)
            {
                return new MinioClient(_endpoint, _accessKey, _secretKey).WithSSL();
            }

            return new MinioClient(_endpoint, _accessKey, _secretKey);
        }

        public string GetMIMEType(string extension)
        {
            string MIMEType = string.Empty;
            switch (extension.ToLower())
            {
                case "xls":
                    MIMEType = "application/vnd.ms-excel";
                    break;
                case "xlsx":
                    MIMEType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case "pdf":
                    MIMEType = "application/pdf";
                    break;
                case "html":
                    MIMEType = "text/html";
                    break;
                case "txt":
                    MIMEType = "text/plain";
                    break;
                case "doc":
                    MIMEType = "application/msword";
                    break;
                case "docx":
                    MIMEType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case "jpg":
                case "jpeg":
                    MIMEType = "image/jpeg";
                    break;
                case "png":
                    MIMEType = "image/png";
                    break;
                case "gif":
                    MIMEType = "image/gif";
                    break;
                case "webp":
                    MIMEType = "image/webp";
                    break;
                case "bmp":
                    MIMEType = "image/bmp";
                    break;
                case "heic":
                    MIMEType = "image/heic";
                    break;
                case "heif":
                    MIMEType = "image/heif";
                    break;
                case "csv":
                    MIMEType = "text/csv";
                    break;
            }

            return MIMEType;
        }

        private string ResolveUploadContentType(string objectName, Stream data, string providedContentType, string filePath = null)
        {
            var signatureType = DetectContentTypeBySignature(data);
            if (!string.IsNullOrWhiteSpace(signatureType))
            {
                return signatureType;
            }

            var extType = DetectContentTypeByExtension(objectName, filePath);
            if (!string.IsNullOrWhiteSpace(extType))
            {
                return extType;
            }

            if (!string.IsNullOrWhiteSpace(providedContentType)
                && !string.Equals(providedContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
            {
                return providedContentType;
            }

            return "application/octet-stream";
        }

        private string DetectContentTypeByExtension(string objectName, string filePath)
        {
            var name = !string.IsNullOrWhiteSpace(objectName) ? objectName : filePath;
            var extension = Path.GetExtension(name)?.TrimStart('.');
            if (string.IsNullOrWhiteSpace(extension))
            {
                return string.Empty;
            }

            return GetMIMEType(extension) ?? string.Empty;
        }

        private string DetectContentTypeBySignature(Stream data)
        {
            if (data == null || !data.CanRead || !data.CanSeek)
            {
                return string.Empty;
            }

            var originalPosition = data.Position;
            try
            {
                var header = new byte[16];
                var read = data.Read(header, 0, header.Length);

                if (read >= 12)
                {
                    var brand = Encoding.ASCII.GetString(header, 4, 8).ToLowerInvariant();
                    if (brand == "ftypheic" || brand == "ftypheix" || brand == "ftyphevc" || brand == "ftyphevx" || brand == "ftypmif1" || brand == "ftypmsf1")
                    {
                        return "image/heic";
                    }
                }

                if (read >= 4 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47)
                {
                    return "image/png";
                }

                if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                {
                    return "image/jpeg";
                }

                if (read >= 4 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46)
                {
                    return "application/pdf";
                }

                return string.Empty;
            }
            finally
            {
                data.Position = originalPosition;
            }
        }

        private string GetBucketCacheKey()
        {
            return $"{_endpoint}|{_bucketName}";
        }

        private async Task EnsureBucketExistsAsync(CancellationToken ct = default)
        {
            var cacheKey = GetBucketCacheKey();
            if (_bucketExistsCache.TryGetValue(cacheKey, out var exists) && exists)
            {
                return;
            }

            var gate = _bucketExistsLocks.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync(ct);
            try
            {
                if (_bucketExistsCache.TryGetValue(cacheKey, out exists) && exists)
                {
                    return;
                }

                var found = await _minio.BucketExistsAsync(_bucketName);
                if (!found)
                {
                    await _minio.MakeBucketAsync(_bucketName);
                }

                _bucketExistsCache[cacheKey] = true;
            }
            finally
            {
                gate.Release();
            }
        }

        private static bool IsRetryable(Exception ex)
        {
            return ex is ConnectionException
                || ex is TimeoutException
                || ex is TaskCanceledException
                || ex is OperationCanceledException;
        }

        private async Task ExecuteWithRetryAsync(
            Func<Task> action,
            string actionName,
            string area,
            CancellationToken ct = default)
        {
            var delays = new[] { 0, 300, 1200 };
            Exception lastEx = null;

            for (int i = 0; i < delays.Length; i++)
            {
                ct.ThrowIfCancellationRequested();

                if (delays[i] > 0)
                {
                    await Task.Delay(delays[i], ct);
                }

                try
                {
                    await action();
                    return;
                }
                catch (Exception ex) when (IsRetryable(ex))
                {
                    lastEx = ex;
                    await LogMinioNetworkErrorAsync(actionName, area, ex, ct);
                }
            }

            throw lastEx ?? new Exception($"MinIO {actionName} failed after retries.");
        }

        private static string BuildExceptionChain(Exception ex)
        {
            var sb = new StringBuilder();
            var cur = ex;
            while (cur != null)
            {
                if (sb.Length > 0) sb.Append(" --> ");
                sb.Append(cur.GetType().Name).Append(": ").Append(cur.Message);
                cur = cur.InnerException;
            }
            return sb.ToString();
        }

        private static (string host, int port) ParseEndpoint(string endpoint, bool isSsl)
        {
            var parts = endpoint.Split(':');
            var host = parts[0];
            var port = parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : (isSsl ? 443 : 80);
            return (host, port);
        }

        private async Task<string> ProbeNetworkAsync(string endpoint, bool isSsl, CancellationToken ct)
        {
            var (host, port) = ParseEndpoint(endpoint, isSsl);
            var sw = Stopwatch.StartNew();

            try
            {
                var ips = await Dns.GetHostAddressesAsync(host);
                if (ips == null || ips.Length == 0)
                {
                    return $"DNS_FAIL host={host} no_ip elapsedMs={sw.ElapsedMilliseconds}";
                }
            }
            catch (Exception ex)
            {
                return $"DNS_FAIL host={host} err={ex.Message} elapsedMs={sw.ElapsedMilliseconds}";
            }

            try
            {
                using var tcp = new TcpClient();
                var connectTask = tcp.ConnectAsync(host, port);
                var completed = await Task.WhenAny(connectTask, Task.Delay(TimeSpan.FromSeconds(5), ct));
                if (completed != connectTask || !tcp.Connected)
                {
                    return $"TCP_FAIL host={host} port={port} timeout elapsedMs={sw.ElapsedMilliseconds}";
                }

                if (isSsl)
                {
                    using var ssl = new SslStream(tcp.GetStream(), false, (sender, cert, chain, errors) => true);
                    await ssl.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
                    {
                        TargetHost = host,
                        EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                    }, ct);
                }
            }
            catch (AuthenticationException ex)
            {
                return $"TLS_FAIL host={host} port={port} err={ex.Message} elapsedMs={sw.ElapsedMilliseconds}";
            }
            catch (Exception ex)
            {
                return $"TCP_FAIL host={host} port={port} err={ex.Message} elapsedMs={sw.ElapsedMilliseconds}";
            }

            return $"NETWORK_OK host={host} port={port} ssl={isSsl} elapsedMs={sw.ElapsedMilliseconds}";
        }

        private async Task LogMinioNetworkErrorAsync(string action, string area, Exception ex, CancellationToken ct = default)
        {
            string probe;
            try
            {
                probe = await ProbeNetworkAsync(_endpoint, _isSSL, ct);
            }
            catch (Exception probeEx)
            {
                probe = $"PROBE_FAIL err={probeEx.Message}";
            }

            _logger.LogError(ex,
                "MinIO {Action} failed. Area={Area}, Endpoint={Endpoint}, Bucket={Bucket}, Probe={Probe}, ExceptionChain={ExceptionChain}",
                action, area, _endpoint, _bucketName, probe, BuildExceptionChain(ex));
        }
    }
}
