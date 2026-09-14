﻿using Abp.Application.Services;
using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using ERS.DTO;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ERS.Data
{
    public class TaxDataSyncService : ApplicationService, ITaxDataSyncService
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private ERSDbContext _eRSDbContext;
        private ICorporateRegistrationRepository _iCorporateRegistrationRepository;
        public TaxDataSyncService(
            ICorporateRegistrationRepository iCorporateRegistrationRepository, ERSDbContext eRSDbContext)
        {
            _iCorporateRegistrationRepository = iCorporateRegistrationRepository;
            _eRSDbContext = eRSDbContext;
        }

        public async Task DownloadTaxDataAndSync()
        {
            string url = "https://eip.fia.gov.tw/data/BGMOPEN1.csv";
            try
            {
                Console.WriteLine("sync tax data job start");

                using (HttpClient client = new HttpClient())
                {
                    // 发起 GET 请求下载 CSV 文件
                    using (HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                    {
                        response.EnsureSuccessStatusCode(); // 确保请求成功

                        // 获取响应流（stream）
                        using (Stream stream = await response.Content.ReadAsStreamAsync())
                            await ConvertDataAndSyncDB(stream);
                    }
                }

                Console.WriteLine("sync tax data job end");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error updating tax data: " + e.Message);
                //出現異常時，透過底下API，通知teams群組
                string expurl = "https://defaultde0795e0d7c04eebb9bbbc94d8980d.3b.environment.api.powerplatform.com:443/powerautomate/automations/direct/workflows/4f5b46a6dd3d454897a1ec4b3bad4921/triggers/manual/paths/invoke?api-version=1&sp=%2Ftriggers%2Fmanual%2Frun&sv=1.0&sig=a1XvvtGWkE-M25REbpP4Ccvq-VC7x01VQsLKIxLznTU";
                using var httpClient = new HttpClient();
                // 构造 JSON 参数

                // 定义Adaptive Card内容
                var body = new
                {
                    Schema = "http://adaptivecards.io/schemas/adaptive-card.json",
                    type = "AdaptiveCard",
                    version = "1.3",
                    body = new object[]
                    {
                        new
                        {
                            type = "TextBlock",
                            text = "稅籍資料更新異常，請檢查！",
                            weight = "Bolder",
                            size = "Medium"
                        },
                        new
                        {
                            type = "TextBlock",
                            text =  e.Message,
                            wrap = true
                        },
                        new
                        {
                            type = "TextBlock",
                            text = "此消息由系統發出",
                            wrap = true
                        }
                    }
                };

                // 定义Teams消息内容
                var message = new
                {
                    type = "message",
                    attachments = new[]
                    {
                        new
                        {
                            contentType = "application/vnd.microsoft.card.adaptive",
                            content = body
                        }
                    }
                };
                // 转换为 JSON
                string jsonMessage = JsonSerializer.Serialize(message, new JsonSerializerOptions
                {
                    WriteIndented = true  // 格式化 JSON
                });

                // 序列化为 JSON
                var jsonContent = new StringContent(jsonMessage, Encoding.UTF8, "application/json");

                // 发送 POST 请求
                var response = await httpClient.PostAsync(expurl, jsonContent);
            }
        }

        public async Task ConvertDataAndSyncDB(Stream csvContent)
        {
            using (var reader = new StreamReader(csvContent))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                List<CorporateRegistration> batch = new List<CorporateRegistration>();
                int batchSize = 1000; // 可根据实际情况调整
                csv.Read();
                csv.ReadHeader();
                var updateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                Console.WriteLine("start to read csv data");
                while (csv.Read())
                {
                    var unifiedNo = csv.GetField(1);
                    if (string.IsNullOrWhiteSpace(unifiedNo))
                    {
                        continue;
                    }

                    CorporateRegistration corporateRegistration = new CorporateRegistration();
                    corporateRegistration.unifiedNo = unifiedNo;
                    corporateRegistration.name = csv.GetField(3);
                    corporateRegistration.usesInvoice = csv.GetField(7);
                    corporateRegistration.updateTime = updateTime;
                    batch.Add(corporateRegistration);
                }

                if (batch.Count > 0)
                {
                    await BulkInsertWithRetryAsync(batch);
                }
                Console.WriteLine("read csv finished");
            }
        }

        private async Task BulkInsertWithRetryAsync(List<CorporateRegistration> batch)
        {
            const int maxRetry = 3;
            for (int attempt = 1; attempt <= maxRetry; attempt++)
            {
                try
                {
                    await _eRSDbContext.BulkInsertAsync(batch, new BulkConfig
                    {
                        BatchSize = batch.Count,
                    });
                    return;
                }
                catch (Exception ex) when (attempt < maxRetry)
                {
                    var delayMs = (int)Math.Pow(2, attempt) * 1000;
                    Console.WriteLine($"bulk insert failed (attempt: {attempt}/{maxRetry}), retry in {delayMs}ms, error: {ex.Message}");
                    await Task.Delay(delayMs);
                }
            }

            // 最后一次失败，抛出异常由上层统一处理并通知
            await _eRSDbContext.BulkInsertAsync(batch, new BulkConfig
            {
                BatchSize = batch.Count,
            });
        }

        //测试本地CSV用
        public async Task TestReadCsvFile()
        {
            string filePath = "F:\\rpa\\BGMOPEN1.csv";
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();//这步不能省略，否则表头会被当成资料读出来
                csv.ReadHeader();
                var updateTime = DateTime.Now.ToString("yyyyMMddhhmmss");
                List<CorporateRegistration> ls = new List<CorporateRegistration>();
                while (csv.Read())
                {
                    if (csv.GetField(1) == "")
                    {
                        continue;
                    }
                    CorporateRegistration corporateRegistration = new CorporateRegistration();
                    corporateRegistration.unifiedNo = csv.GetField(1);
                    corporateRegistration.name = csv.GetField(3);
                    corporateRegistration.usesInvoice = csv.GetField(7);
                    corporateRegistration.updateTime = updateTime;
                    ls.Add(corporateRegistration);
                    
                }
                
                var oldDataCount = (await _iCorporateRegistrationRepository.WithDetailsAsync()).Count();
                if (ls.Count > 0 && oldDataCount == 0)
                {
                    await _eRSDbContext.BulkInsertAsync(ls);
                }
            }
        }

        public async Task TruncateTable()
        {
            Console.WriteLine("clear tax data job start");
            await _eRSDbContext.Database.ExecuteSqlRawAsync("call clear_corporate_registration()");
            Console.WriteLine("clear tax data job start");
        }

        public async Task<List<CorporateRegistration>> Search(string unifyNo, string name, int pageIdx, int pageSize)
        {
            List<CorporateRegistration> list = new List<CorporateRegistration>();
            await _eRSDbContext.BulkReadAsync(list);

            Result<List<CorporateRegistration>> result = new Result<List<CorporateRegistration>>()
            {
                data = new List<CorporateRegistration>()
            };
            result.data = list.Skip((pageIdx - 1) * pageSize).Take(pageSize).ToList();
            result.total = list.Count;
            return list;
        }

    }
}
