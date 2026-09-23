using System.Text;
using Analysis_Document.Models;
using azure_ocr_api.src.Analysis_Document.DTOs;
using Microsoft.EntityFrameworkCore.Storage;

namespace azure_ocr_api.src.Analysis_Document.Respositories
{
    public class DIAnalysisDbHandle
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DIAnalysisDbHandle> _logger;
        private const string DefaultNullValue = "no_vaule";
        public DIAnalysisDbHandle(AppDbContext context, ILogger<DIAnalysisDbHandle> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<Boolean> SaveInvoiceContent(InvoiceContent invoiceContent)
        {
            try
            {
                if (invoiceContent != null)
                {
                    var sql = @"INSERT INTO ocr_invoice_content
                (file_id,client_id,model_id,model_type, file_result_id, file_type, file_name, invoice_title, machine_no, invoice_code, invoice_id, invoice_date, verification_code, 
                buyer_name, buyer_tax_id, buyer_address, buyer_bank_and_account, password_area, seller_name, seller_tax_id, seller_address, seller_bank_and_account, 
                items, sub_amount, tax_amount, amount, amount_cn, payee, reviewer, invoice_issuer, seller_seal, seller_tax_id_seal, file_save_path, ocr_content, 
                request_time, ocr_start_time, ocr_completed_time, minio_start_time, minio_completed_time)
                VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, 
                {23}, {24}, {25}, {26}, {27}, {28}, {29}, {30}, {31}, {32}, {33}, {34}, {35}, {36},{37},{38})";
                    await _context.MyExecuteSqlRawAsync(sql,
                    invoiceContent.file_id ?? DefaultNullValue,
                    invoiceContent.client_id ?? DefaultNullValue,
                    invoiceContent.model_id?.Replace('-', '_') ?? DefaultNullValue,
                    invoiceContent.model_type ?? DefaultNullValue,
                    invoiceContent.file_result_id ?? DefaultNullValue,
                    invoiceContent.file_type ?? DefaultNullValue,
                    invoiceContent.file_name ?? DefaultNullValue,
                    invoiceContent.invoice_title ?? DefaultNullValue,
                    invoiceContent.machine_no ?? DefaultNullValue,
                    invoiceContent.invoice_code ?? DefaultNullValue,
                    invoiceContent.invoice_id ?? DefaultNullValue,
                    invoiceContent.invoice_date ?? DefaultNullValue,
                    invoiceContent.verification_code ?? DefaultNullValue,
                    invoiceContent.buyer_name ?? DefaultNullValue,
                    invoiceContent.buyer_tax_id ?? DefaultNullValue,
                    invoiceContent.buyer_address ?? DefaultNullValue,
                    invoiceContent.buyer_bank_and_account ?? DefaultNullValue,
                    invoiceContent.password_area ?? DefaultNullValue,
                    invoiceContent.seller_name ?? DefaultNullValue,
                    invoiceContent.seller_tax_id ?? DefaultNullValue,
                    invoiceContent.seller_address ?? DefaultNullValue,
                    invoiceContent.seller_bank_and_account ?? DefaultNullValue,
                    invoiceContent.items ?? DefaultNullValue,
                    invoiceContent.sub_amount == DefaultNullValue ? 0.0 : double.Parse(invoiceContent.sub_amount),
                    invoiceContent.tax_amount == DefaultNullValue ? 0.0 : double.Parse(invoiceContent.tax_amount),
                    invoiceContent.amount == DefaultNullValue ? 0.0 : double.Parse(invoiceContent.amount),
                    invoiceContent.amount_cn ?? DefaultNullValue,
                    invoiceContent.payee ?? DefaultNullValue,
                    invoiceContent.reviewer ?? DefaultNullValue,
                    invoiceContent.invoice_issuer ?? DefaultNullValue,
                    invoiceContent.seller_seal ?? DefaultNullValue,
                    invoiceContent.seller_tax_id_in_seal ?? DefaultNullValue,
                    invoiceContent.file_save_path ?? DefaultNullValue,
                    invoiceContent.ocr_content ?? DefaultNullValue,
                    invoiceContent.request_time ?? DateTime.MinValue,
                    invoiceContent.ocr_start_time ?? DateTime.MinValue,
                    invoiceContent.ocr_completed_time ?? DateTime.MinValue,
                    invoiceContent.minio_start_time ?? DateTime.MinValue,
                    invoiceContent.minio_completed_time ?? DateTime.MinValue);
                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveInvoiceContent error");
                throw new InvalidOperationException("SaveInvoiceContent error");
            }
        }

        public async Task<Boolean> SaveInvoiceContentConfidence(InvoiceContentConfidence invoiceContentConfidence)
        {
            try
            {
                if (invoiceContentConfidence != null)
                {
                    var sql = @"INSERT INTO ocr_invoice_content_confidence(file_id,file_result_id, file_type, file_name, overall_confidence, 
                invoice_title, machine_no, invoice_code, invoice_id, invoice_date, verification_code, buyer_name, buyer_tax_id, buyer_address, buyer_bank_and_account, 
                password_area, seller_name, seller_tax_id, seller_address, seller_bank_and_account, items, sub_amount, tax_amount, amount, amount_cn, 
                payee, reviewer, invoice_issuer, seller_seal, seller_tax_id_seal)
                VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, 
                {23}, {24}, {25}, {26}, {27}, {28}, {29})";
                    await _context.MyExecuteSqlRawAsync(sql,
                    invoiceContentConfidence.file_id ?? DefaultNullValue,
                    invoiceContentConfidence.file_result_id ?? DefaultNullValue,
                    invoiceContentConfidence.file_type ?? DefaultNullValue,
                    invoiceContentConfidence.file_name ?? DefaultNullValue,
                    invoiceContentConfidence.overall_confidence,
                    invoiceContentConfidence.invoice_title ?? 0.0f,
                    invoiceContentConfidence.machine_no ?? 0.0f,
                    invoiceContentConfidence.invoice_code ?? 0.0f,
                    invoiceContentConfidence.invoice_id ?? 0.0f,
                    invoiceContentConfidence.invoice_date ?? 0.0f,
                    invoiceContentConfidence.verification_code ?? 0.0f,
                    invoiceContentConfidence.buyer_name ?? 0.0f,
                    invoiceContentConfidence.buyer_tax_id ?? 0.0f,
                    invoiceContentConfidence.buyer_address ?? 0.0f,
                    invoiceContentConfidence.buyer_bank_and_account ?? 0.0f,
                    invoiceContentConfidence.password_area ?? 0.0f,
                    invoiceContentConfidence.seller_name ?? 0.0f,
                    invoiceContentConfidence.seller_tax_id ?? 0.0f,
                    invoiceContentConfidence.seller_address ?? 0.0f,
                    invoiceContentConfidence.seller_bank_and_account ?? 0.0f,
                    invoiceContentConfidence.items ?? 0.0f,
                    invoiceContentConfidence.sub_amount,
                    invoiceContentConfidence.tax_amount,
                    invoiceContentConfidence.amount,
                    invoiceContentConfidence.amount_cn ?? 0.0f,
                    invoiceContentConfidence.payee ?? 0.0f,
                    invoiceContentConfidence.reviewer ?? 0.0f,
                    invoiceContentConfidence.invoice_issuer ?? 0.0f,
                    invoiceContentConfidence.seller_seal ?? 0.0f,
                    invoiceContentConfidence.seller_tax_id_in_seal ?? 0.0f
                    );
                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveInvoiceContentConfidence error");
                throw new InvalidOperationException("SaveInvoiceContentConfidence error");
            }
        }

        public async Task<Boolean> SaveInvoiceContentItems(List<InvoiceContentItems> invoiceContentItemsList)
        {
            try
            {
                if (invoiceContentItemsList != null)
                {
                    foreach (var invoiceContentItems in invoiceContentItemsList)
                    {
                        var sql = @"INSERT INTO ocr_invoice_content_item(file_id, file_result_id, item_no, item_name, item_unit, item_quantity, unit_price, amount, tax_rate, tax_amount)
                    VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9})";
                        await _context.MyExecuteSqlRawAsync(sql,
                        invoiceContentItems.file_id ?? DefaultNullValue,
                        invoiceContentItems.file_result_id ?? DefaultNullValue,
                        invoiceContentItems.item_no ?? DefaultNullValue,
                        invoiceContentItems.item_name ?? DefaultNullValue,
                        invoiceContentItems.item_unit ?? 0.0f,
                        invoiceContentItems.item_quantity ?? 0,
                        invoiceContentItems.unit_price ?? 0.0f,
                        invoiceContentItems.amount ?? 0.0f,
                        invoiceContentItems.tax_rate ?? 0.0f,
                        invoiceContentItems.tax_amount ?? 0.0f
                        );
                    }

                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "invoiceContentItemsList error");
                throw new InvalidOperationException("invoiceContentItemsList error");
            }
        }

        public async Task<Boolean> SaveInvoiceContentItemsConfidence(List<InvoiceContentItemsConfidence> invoiceContentItemsConfidenceList)
        {
            try
            {
                if (invoiceContentItemsConfidenceList != null)
                {
                    foreach (var invoiceContentItemsConfidence in invoiceContentItemsConfidenceList)
                    {
                        var sql = @"INSERT INTO ocr_invoice_content_item_confidence(file_id, file_result_id, item_no, item_name, 
                    item_unit, item_quantity, unit_price, amount, tax_rate, tax_amount)
                    VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9})";
                        await _context.MyExecuteSqlRawAsync(sql,
                        invoiceContentItemsConfidence.file_id ?? DefaultNullValue,
                        invoiceContentItemsConfidence.file_result_id ?? DefaultNullValue,
                        invoiceContentItemsConfidence.item_no ?? DefaultNullValue,
                        invoiceContentItemsConfidence.item_name ?? 0.0f,
                        invoiceContentItemsConfidence.item_unit ?? 0.0f,
                        invoiceContentItemsConfidence.item_quantity ?? 0.0f,
                        invoiceContentItemsConfidence.unit_price ?? 0.0f,
                        invoiceContentItemsConfidence.amount ?? 0.0f,
                        invoiceContentItemsConfidence.tax_rate ?? 0.0f,
                        invoiceContentItemsConfidence.tax_amount ?? 0.0f
                        );
                    }

                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "invoiceContentItemsConfidenceList error");
                throw new InvalidOperationException("invoiceContentItemsConfidenceList error");
            }
        }

        public async Task<Boolean> SaveModelField(List<ModelFields> modelFields)
        {
            try
            {
                foreach (var model in modelFields)
                {
                    if (model.model_fields != null)
                    {
                        foreach (var item in model.model_fields)
                        {
                            var sql = @"INSERT INTO model_field(api_version, com_model_id, com_model_name, 
                      model_id, model_name, column_name, column_type, save_time, update_time)
                      VALUES({0}, {1}, {2}, {3}, {4}, {5}, {6}, now(), now())";
                            await _context.MyExecuteSqlRawAsync(sql,
                            model.api_version ?? DefaultNullValue,
                            model.com_model_id?.Replace('-', '_') ?? DefaultNullValue,
                            model.com_model_name ?? DefaultNullValue,
                            model.model_id ?? DefaultNullValue,
                            model.model_name ?? DefaultNullValue,
                            item.column_name ?? DefaultNullValue,
                            item.column_type ?? DefaultNullValue
                            );
                        }
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveModelField error");
                throw new InvalidOperationException("SaveModelField error");
            }
        }

        public async Task<List<ModelFields>> GetModelField(string modelId)
        {
            try
            {
                var sql = @"SELECT api_version, com_model_id, com_model_name, model_id, model_name, column_name, column_type 
                            FROM model_field WHERE model_id = {0}";
                var modelFields = await _context.MyFromSqlRawAsync<ModelFields>(sql, modelId?.Replace('-', '_') ?? string.Empty);
                return modelFields;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelField error");
                throw new InvalidOperationException("GetModelField error");
            }
        }

        public async Task<Boolean> SaveItemField(List<ModelFieldsItemArray> modelFieldsItemArray)
        {
            try
            {
                if (modelFieldsItemArray != null)
                {
                    foreach (var item in modelFieldsItemArray)
                    {
                        if (item.column_array != null)
                        {
                            //如果model_id已存在，則不插入
                            var sql = @"SELECT count(1) count FROM model_item_field WHERE model_id = {0}";
                            List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql, item.model_id?.Replace('-', '_') ?? string.Empty);
                            if (dBCount[0].count > 0)
                            {
                                continue;
                            }
                            foreach (var column in item.column_array)
                            {
                                sql = @"INSERT INTO model_item_field
                             (api_version, model_id, model_name, column_name, column_type, save_time, update_time)
                            VALUES({0}, {1}, {2}, {3}, {4}, now(), now())";
                                await _context.MyExecuteSqlRawAsync(sql,
                                item.api_version ?? DefaultNullValue,
                                item.model_id?.Replace('-', '_') ?? DefaultNullValue,
                                item.model_name ?? DefaultNullValue,
                                column.column_name ?? DefaultNullValue,
                                column.column_type ?? DefaultNullValue
                                );
                            }
                        }
                    }

                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveItemField error");
                throw new InvalidOperationException("SaveItemField error");
            }
        }

        public async Task<List<ModelFieldsItemArray>> GetItemField(string modelId)
        {
            try
            {
                var sql = @"SELECT api_version, model_id, model_name, column_name, column_type 
                            FROM model_item_field WHERE model_id = {0}";
                var modelFieldsItemArray = await _context.MyFromSqlRawAsync<ModelFieldsItemArray>(sql, modelId?.Replace('-', '_') ?? string.Empty);
                return modelFieldsItemArray;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetItemField error");
                throw new InvalidOperationException("GetItemField error");
            }
        }

        public async Task<Boolean> SaveModelInfo(ModelInfo modelInfo)
        {
            try
            {
                if (modelInfo != null)
                {
                    var sql = @"INSERT INTO model_info
                  (region, inv_type, com_model_id, ocr_endpoint, ocr_key, clientid, save_time, update_time)
                VALUES({0}, {1}, {2}, {3}, {4}, {5}, now(), now())";
                    await _context.MyExecuteSqlRawAsync(sql,
                    modelInfo.region ?? DefaultNullValue,
                    modelInfo.inv_type ?? DefaultNullValue,
                    modelInfo.com_model_id ?? DefaultNullValue,
                    modelInfo.endPoint ?? DefaultNullValue,
                    modelInfo.key ?? DefaultNullValue,
                    modelInfo.client_id ?? DefaultNullValue
                    );
                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveModelInfo error");
                throw new InvalidOperationException("SaveModelInfo error");
            }
        }

        public async Task<ModelInfo> GetModelInfo(string region, string invType)
        {
            try
            {
                var sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info WHERE region = {0} and inv_type = {1} 
                            ORDER BY save_time DESC LIMIT 1";
                List<ModelInfo> modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, region, invType);
                if (modelInfos.Count == 0)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info WHERE region = {0} and inv_type = {1} 
                            ORDER BY save_time DESC LIMIT 1";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, region, "*");
                }
                if (modelInfos.Count == 0)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info WHERE region = {0} and inv_type = {1} 
                            ORDER BY save_time DESC LIMIT 1";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, "*", "*");
                }
                return modelInfos.FirstOrDefault()!;

            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelInfo error");
                throw new InvalidOperationException("GetModelInfo error");
            }
        }

        public async Task<ModelInfo> CheckModelInfoExists(string region, string invType, string comModelId)
        {
            try
            {
                var sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info WHERE region = {0} and inv_type = {1} and com_model_id = {2}
                            ORDER BY save_time DESC LIMIT 1";
                List<ModelInfo> modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, region, invType, comModelId?.Replace('-', '_') ?? string.Empty);
                return modelInfos.FirstOrDefault()!;

            }
            catch (Exception e)
            {
                _logger.LogError(e, "CheckModelInfoExists error");
                throw new InvalidOperationException("CheckModelInfoExists error");
            }
        }

        public async Task<List<ModelInfo>> GetModelInfo(ModelInfo modelInfo)
        {
            var sql = "";
            List<ModelInfo> modelInfos = new List<ModelInfo>();
            try
            {
                if (modelInfo == null || (modelInfo.region == null && modelInfo.com_model_id == null && modelInfo.client_id == null && modelInfo.endPoint == null))
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, "");
                }
                else if (modelInfo.region != null && modelInfo.com_model_id != null
                    && modelInfo.client_id != null && modelInfo.endPoint != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE region = {0} and com_model_id = {1} and clientid = {2} and ocr_endpoint = {3}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.region, modelInfo.com_model_id,
                                    modelInfo.client_id, modelInfo.endPoint);
                }
                else if (modelInfo.region != null && modelInfo.com_model_id != null && modelInfo.client_id != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE region = {0} and com_model_id = {1} and clientid = {2}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(
                        sql,
                        modelInfo.region ?? string.Empty,
                        modelInfo.com_model_id,
                        modelInfo.client_id ?? string.Empty
                    );
                }
                else if (modelInfo.region != null && modelInfo.com_model_id != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE region = {0} and com_model_id = {1}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.region, modelInfo.com_model_id);
                }
                else if (modelInfo.region != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE region = {0}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.region);
                }
                else if (modelInfo.com_model_id != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE com_model_id = {0}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.com_model_id);
                }
                else if (modelInfo.client_id != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE clientid = {0}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.client_id);
                }
                else if (modelInfo.endPoint != null)
                {
                    sql = @"SELECT region, inv_type, com_model_id, ocr_endpoint endPoint, ocr_key key, clientid client_id
                            FROM model_info 
                            WHERE ocr_endpoint = {0}
                            ORDER BY save_time";
                    modelInfos = await _context.MyFromSqlRawAsync<ModelInfo>(sql, modelInfo.endPoint);
                }
                return modelInfos;

            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelInfo error");
                throw new InvalidOperationException("GetModelInfo error");
            }
        }

        public async Task<List<ModelFieldsTable>> GetModelFields(string com_model_id)
        {
            try
            {
                var sql = @"SELECT api_version, com_model_id, com_model_name, model_id, model_name,column_name, column_type
                            FROM model_field WHERE com_model_id = {0} 
                            ORDER BY save_time";
                var modelFields = await _context.MyFromSqlRawAsync<ModelFieldsTable>(sql, com_model_id?.Replace('-', '_') ?? string.Empty);
                return modelFields;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelFields error");
                throw new InvalidOperationException("GetModelFields error");
            }
        }

        public async Task<List<ModelFieldsItemTable>> GetModelItemFields(string model_id)
        {
            try
            {
                var sql = @"SELECT api_version, model_id, model_name, column_name, column_type
                            FROM model_item_field WHERE model_id = {0} 
                            ORDER BY save_time";
                var modelFieldsItemArray = await _context.MyFromSqlRawAsync<ModelFieldsItemTable>(sql, model_id?.Replace('-', '_') ?? string.Empty);
                return modelFieldsItemArray;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelItemFields error");
                throw new InvalidOperationException("GetModelItemFields error");
            }
        }


        public async Task<Boolean> CheckTableExist(string tableName)
        {
            tableName = tableName.ToLower();
            try
            {
                var sql = $"SELECT count(1) count FROM information_schema.tables WHERE table_name = '{tableName}'";
                List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql);
                return dBCount[0].count > 0;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CheckTableExist error");
                throw new InvalidOperationException("CheckTableExist error");
            }
        }

        public async Task<bool> CreateModelTable(List<ModelFields> tableFields)
        {
            try
            {
                if (tableFields != null)
                {
                    foreach (var field in tableFields)
                    {
                        //如果table已存在，則不創建
                        var sql1 = $"SELECT count(1) count FROM information_schema.tables WHERE table_name = '{field.model_id?.ToLower() ?? string.Empty}'";
                        List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql1);
                        if (dBCount[0].count > 0)
                        {
                            continue;
                        }
                        var sql = new StringBuilder($"CREATE TABLE {(field.model_id?.ToLower().Replace('-', '_') ?? "default_table_name")} (");
                        sql.Append($"com_model_id varchar(200),");
                        sql.Append($"model_id varchar(200),");
                        sql.Append($"file_id varchar(200),");
                        if (field.model_fields != null)
                        {
                            foreach (var item in field.model_fields)
                            {
                                if (item.column_type == "string")
                                {
                                    sql.Append($"{item.column_name} varchar(255),");
                                }
                                else if (item.column_type == "int")
                                {
                                    sql.Append($"{item.column_name} int4,");
                                }
                                else if (item.column_type == "number")
                                {
                                    sql.Append($"{item.column_name} numeric(20,10),");
                                }
                                else if (item.column_type == "date")
                                {
                                    sql.Append($"{item.column_name} varchar(10),");
                                }
                                else if (item.column_type == "array")
                                {
                                    sql.Append($"{item.column_name} text,");
                                }
                                else
                                {
                                    sql.Append($"{item.column_name} varchar(255),");
                                }
                            }
                            sql.Append($"minio_file_path varchar(200),");
                            sql.Append($"requesttime timestamp,");
                            sql.Append($"ocr_start_time timestamp,");
                            sql.Append($"ocr_completed_time timestamp,");
                            sql.Append($"minio_start_time timestamp,");
                            sql.Append($"minio_completed_time timestamp,");
                            sql.Append($"savetime timestamp default now(),");
                            sql.Append($"userid varchar(50),");
                            sql.Append($"ocr_content text,");
                            sql.Append($"confidence numeric(20,10),");
                        }
                        sql.Length--; // Remove the last comma
                        sql.Append(");");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_')}_savetime ON {field.model_id.ToLower()?.Replace('-', '_')} (savetime);");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_')}_file_id ON {field.model_id.ToLower()?.Replace('-', '_')} (file_id);");
                        await _context.MyExecuteSqlRawAsync(sql.ToString());
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CreateTable error");
                throw new InvalidOperationException("CreateTable error");
            }
        }

        public async Task<bool> CreateModelConfidenceTable(List<ModelFields> tableFields)
        {
            try
            {
                if (tableFields != null)
                {
                    foreach (var field in tableFields)
                    {
                        //如果table已存在，則不創建
                        var sql1 = $"SELECT count(1) count FROM information_schema.tables WHERE table_name = '{field.model_id.ToLower()?.Replace('-', '_') + "_cf"}'";
                        List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql1);
                        if (dBCount[0].count > 0)
                        {
                            continue;
                        }
                        var sql = new StringBuilder($"CREATE TABLE {field.model_id.ToLower()?.Replace('-', '_') + "_cf"} (");
                        sql.Append($"com_model_id varchar(200),");
                        sql.Append($"model_id varchar(200),");
                        sql.Append($"file_id varchar(200),");
                        if (field.model_fields != null)
                        {
                            foreach (var item in field.model_fields)
                            {
                                sql.Append($"{item.column_name} numeric(20,10),");
                            }
                            sql.Append($"savetime timestamp default now(),");
                        }
                        sql.Length--; // Remove the last comma
                        sql.Append(");");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_cf"}_savetime ON {field.model_id.ToLower()?.Replace('-', '_') + "_cf"} (savetime);");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_cf"}_file_id ON {field.model_id.ToLower()?.Replace('-', '_') + "_cf"} (file_id);");
                        await _context.MyExecuteSqlRawAsync(sql.ToString());
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CreateTable error");
                throw new InvalidOperationException("CreateTable error");
            }
        }

        public async Task<List<TableColumnsInfo>> GetTableColumnsInfo(string tableName)
        {
            tableName = tableName.ToLower()?.Replace('-', '_') ?? string.Empty;
            try
            {
                var sql = $"SELECT column_name, data_type, character_maximum_length, is_nullable, column_default " +
                          $" FROM information_schema.columns WHERE table_name = '{tableName}'  order by ordinal_position ";
                var tableColumnsInfo = await _context.MyFromSqlRawAsync<TableColumnsInfo>(sql);
                return tableColumnsInfo;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetTableColumnsInfo error");
                throw new InvalidOperationException("GetTableColumnsInfo error");
            }
        }

        public async Task<List<T>> GetTableDataInfo<T>(string table_name, DateTime start_time, DateTime end_time)
        {
            table_name = table_name.ToLower()?.Replace('-', '_') ?? string.Empty;
            try
            {
                var sql = $"SELECT * FROM {table_name} WHERE savetime >= '{start_time}' AND savetime <= '{end_time}'";
                //var tableDataInfo = await _context.MyFromSqlRawAsync<List<T>>(sql);
                var tableDataInfo = _context.MyExecuteRawSql(sql);
                if (tableDataInfo != null && tableDataInfo.Count > 0)
                {
                    return tableDataInfo.Cast<T>().ToList();
                }
                else
                {
                    return new List<T>();
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetTableDataInfo error");
                throw new InvalidOperationException("GetTableDataInfo error");
            }
        }

        public async Task<bool> CreateModelItemTable(List<ModelFieldsItemArray> tableFields)
        {
            try
            {
                if (tableFields != null)
                {
                    foreach (var field in tableFields)
                    {
                        //如果table已存在，則不創建
                        var sql1 = $"SELECT count(1) count FROM information_schema.tables WHERE table_name = '{field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name}'";
                        List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql1);
                        if (dBCount[0].count > 0)
                        {
                            continue;
                        }
                        var sql = new StringBuilder($"CREATE TABLE {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name} (");
                        sql.Append($"model_id varchar(200),");
                        sql.Append($"file_id varchar(200),");
                        if (field.column_array != null)
                        {
                            foreach (var item in field.column_array)
                            {
                                if (item.column_type == "string")
                                {
                                    sql.Append($"{item.column_name} varchar(255),");
                                }
                                else if (item.column_type == "int")
                                {
                                    sql.Append($"{item.column_name} int4,");
                                }
                                else if (item.column_type == "number")
                                {
                                    sql.Append($"{item.column_name} numeric(20,10),");
                                }
                                else if (item.column_type == "date")
                                {
                                    sql.Append($"{item.column_name} varchar(10),");
                                }
                                else
                                {
                                    sql.Append($"{item.column_name} varchar(255),");
                                }
                            }
                            sql.Append($"savetime timestamp default now(),");
                        }
                        sql.Length--; // Remove the last comma
                        sql.Append(");");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name}_savetime ON {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name} (savetime);");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name}_file_id ON {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name} (file_id);");
                        await _context.MyExecuteSqlRawAsync(sql.ToString());
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CreateTable error");
                throw new InvalidOperationException("CreateTable error");
            }
        }
        public async Task<bool> CreateModelConfidenceItemTable(List<ModelFieldsItemArray> tableFields)
        {
            try
            {
                if (tableFields != null)
                {
                    foreach (var field in tableFields)
                    {
                        //如果table已存在，則不創建
                        var sql1 = $"SELECT count(1) count FROM information_schema.tables WHERE table_name = '{field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"}'";
                        List<DBCount> dBCount = await _context.MyFromSqlRawAsync<DBCount>(sql1);
                        if (dBCount[0].count > 0)
                        {
                            continue;
                        }
                        var sql = new StringBuilder($"CREATE TABLE {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"} (");
                        sql.Append($"model_id varchar(200),");
                        sql.Append($"file_id varchar(200),");
                        if (field.column_array != null)
                        {
                            foreach (var item in field.column_array)
                            {
                                sql.Append($"{item.column_name} numeric(20,10),");
                            }
                            sql.Append($"savetime timestamp default now(),");
                        }
                        sql.Length--; // Remove the last comma
                        sql.Append(");");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"}_savetime ON {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"} (savetime);");
                        sql.Append($"CREATE INDEX {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"}_file_id ON {field.model_id.ToLower()?.Replace('-', '_') + "_" + field.column_name + "_cf"} (file_id);");
                        await _context.MyExecuteSqlRawAsync(sql.ToString());
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CreateTable error");
                throw new InvalidOperationException("CreateTable error");
            }
        }

        public async Task<Boolean> SaveAnalysisResult(AnalysisResult analysisResult)
        {
            try
            {
                if (analysisResult != null)
                {
                    var sql = new StringBuilder($"INSERT INTO {analysisResult.model_id?.Replace('-', '_')} ");
                    sql.Append($"(com_model_id, model_id,file_id, ");
                    if (analysisResult.analysis_result != null)
                    {
                        foreach (var item in analysisResult.analysis_result)
                        {
                            sql.Append($"{item.key},");
                        }
                    }
                    sql.Append($"minio_file_path,requesttime, ocr_start_time, ocr_completed_time, minio_start_time, minio_completed_time, savetime, userid,confidence) ");
                    sql.Append("VALUES(");
                    sql.Append($"'{analysisResult.com_model_id}',");
                    sql.Append($"'{analysisResult.model_id}',");
                    sql.Append($"'{analysisResult.file_id}',");
                    if (analysisResult.analysis_result != null)
                    {
                        foreach (var item in analysisResult.analysis_result)
                        {
                            sql.Append($"'{(item.value != null ? item.value.Replace("'", "''") : string.Empty)}',");
                        }
                    }
                    sql.Append($"'{analysisResult.minio_file_path}',");
                    sql.Append($"'{analysisResult.requesttime}',");
                    sql.Append($"'{analysisResult.ocr_start_time}',");
                    sql.Append($"'{analysisResult.ocr_completed_time}',");
                    sql.Append($"'{analysisResult.minio_start_time}',");
                    sql.Append($"'{analysisResult.minio_completed_time}',");
                    sql.Append($"now(),");
                    sql.Append($"'{analysisResult.userid}',");
                   // sql.Append($"'{(analysisResult.ocr_content != null ? analysisResult.ocr_content.Replace("'", "''") : string.Empty)}',");
                    sql.Append($"'{analysisResult.confidence}'");
                    sql.Append(");");
                    
                    await _context.MyExecuteSqlRawAsync(sql.ToString());
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveAnalysisResult error");
                throw new InvalidOperationException("SaveAnalysisResult error");
            }
        }

        public async Task<Boolean> SaveAnalysisResultConfidence(AnalysisResult analysisResultConfidence)
        {
            try
            {
                if (analysisResultConfidence != null)
                {
                    var sql = new StringBuilder($"INSERT INTO {analysisResultConfidence.model_id?.Replace('-', '_') + "_cf"} ");
                    sql.Append($"(com_model_id, model_id,file_id, ");
                    if (analysisResultConfidence.analysis_result != null)
                    {
                        foreach (var item in analysisResultConfidence.analysis_result)
                        {
                            sql.Append($"{item.key},");
                        }
                    }
                    sql.Append($"savetime) ");
                    sql.Append("VALUES(");
                    sql.Append($"'{analysisResultConfidence.com_model_id}',");
                    sql.Append($"'{analysisResultConfidence.model_id}',");
                    sql.Append($"'{analysisResultConfidence.file_id}',");
                    if (analysisResultConfidence.analysis_result != null)
                    {
                        foreach (var item in analysisResultConfidence.analysis_result)
                        {
                            sql.Append($"{item.confidence ?? 0},");
                        }
                    }
                    sql.Append($"now()");
                    sql.Append(");");
                    await _context.MyExecuteSqlRawAsync(sql.ToString());
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveAnalysisResultConfidence error");
                throw new InvalidOperationException("SaveAnalysisResultConfidence error");
            }
        }

        public async Task<Boolean> SaveAnalysisResultItems(AnalysisResultItem analysisResultItems)
        {
            try
            {
                if (analysisResultItems != null)
                {
                    var sql = new StringBuilder($"INSERT INTO {analysisResultItems.model_id?.Replace('-', '_') + "_" + analysisResultItems.content_name} ");
                    sql.Append($"(model_id,file_id, ");
                    if (analysisResultItems.key_value != null)
                    {
                        foreach (var item in analysisResultItems.key_value)
                        {
                            sql.Append($"{item.key},");
                        }
                    }
                    sql.Append($" savetime) ");
                    sql.Append("VALUES(");
                    sql.Append($"'{analysisResultItems.model_id}',");
                    sql.Append($"'{analysisResultItems.file_id}',");
                    if (analysisResultItems.key_value != null)
                    {
                        foreach (var item in analysisResultItems.key_value)
                        {
                            sql.Append($"'{(item.value != null ? item.value.Replace("'", "''") : string.Empty)}',");
                        }
                    }
                    sql.Append($"now()");
                    sql.Append(");");
                    await _context.MyExecuteSqlRawAsync(sql.ToString());
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveAnalysisResultItems error");
                throw new InvalidOperationException("SaveAnalysisResultItems error");
            }
        }

        public async Task<Boolean> SaveAnalysisResultItemsConfidence(AnalysisResultItem analysisResultItemsConfidence)
        {
            try
            {
                if (analysisResultItemsConfidence != null)
                {
                    var sql = new StringBuilder($"INSERT INTO {analysisResultItemsConfidence.model_id?.Replace('-', '_') + "_" + analysisResultItemsConfidence.content_name + "_cf"} ");
                    sql.Append($"(model_id,file_id, ");
                    if (analysisResultItemsConfidence.key_value != null)
                    {
                        foreach (var item in analysisResultItemsConfidence.key_value)
                        {
                            sql.Append($"{item.key},");
                        }
                    }
                    sql.Append($" savetime) ");
                    sql.Append("VALUES(");
                    sql.Append($"'{analysisResultItemsConfidence.model_id}',");
                    sql.Append($"'{analysisResultItemsConfidence.file_id}',");
                    if (analysisResultItemsConfidence.key_value != null)
                    {
                        foreach (var item in analysisResultItemsConfidence.key_value)
                        {
                            sql.Append($"{item.confidence},");
                        }
                    }
                    sql.Append($"now()");
                    sql.Append(");");
                    await _context.MyExecuteSqlRawAsync(sql.ToString());
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SaveAnalysisResultItemsConfidence error");
                throw new InvalidOperationException("SaveAnalysisResultItemsConfidence error");
            }
        }

        public async Task<ModelFields> GetModelFieldsAsync(string com_model_id, string model_name)
        {
            if (model_name == "invoice")
            {
                model_name = "prebuilt-invoice";
            }
            try
            {
                var sql = @"SELECT api_version, com_model_id, com_model_name, model_id, model_name
                            FROM model_field WHERE com_model_id = {0} and (model_name = {1} or model_id = {1})
                            ORDER BY save_time DESC LIMIT 1";
                var modelFields = await _context.MyFromSqlRawAsync<ModelFields>(sql, com_model_id?.Replace('-', '_') ?? string.Empty, model_name ?? string.Empty);
                return modelFields.FirstOrDefault()!;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelFieldsAsync error");
                throw new InvalidOperationException("GetModelFieldsAsync error");
            }
        }

        public async Task<List<ModelFieldsTable>> GetAllModelFieldsAsync()
        {
            try
            {
                var sql = @"SELECT api_version, com_model_id, com_model_name, model_id, model_name, column_name, column_type
                            FROM model_field";
                List<ModelFieldsTable> modelFields = await _context.MyFromSqlRawAsync<ModelFieldsTable>(sql);
                return modelFields;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetAllModelFieldsAsync error");
                throw new InvalidOperationException("GetAllModelFieldsAsync error");
            }
        }


        public async Task<ModelFields> CheckModelFieldExistByComModelId(string com_model_id)
        {
            try
            {
                var sql = @"SELECT api_version, com_model_id, com_model_name, model_id, model_name
                            FROM model_field WHERE com_model_id = {0} 
                            ORDER BY save_time DESC LIMIT 1";
                var modelFields = await _context.MyFromSqlRawAsync<ModelFields>(sql, com_model_id?.Replace('-', '_') ?? string.Empty);
                return modelFields.FirstOrDefault()!;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetModelFieldsAsync error");
                throw new InvalidOperationException("GetModelFieldsAsync error");
            }
        }

        public async Task<Boolean> SaveRequestRecord(RequestRecord requestRecord)
        {
            try
            {
                if (requestRecord != null)
                {
                    var sql = new StringBuilder($"INSERT INTO request_record");
                    sql.Append($"(file_id, file_name, request_region, request_type, request_clientid, com_model_id, model_id, ");
                    sql.Append($"request_time, step, user_id,save_time,return_script) ");
                    sql.Append("VALUES(");
                    sql.Append($"'{requestRecord.file_id}',");
                    sql.Append($"'{requestRecord.file_name}',");
                    sql.Append($"'{requestRecord.request_region}',");
                    sql.Append($"'{requestRecord.request_type}',");
                    sql.Append($"'{requestRecord.request_clientid}',");
                    sql.Append($"'{requestRecord.com_model_id}',");
                    sql.Append($"'{requestRecord.model_id}',");
                    sql.Append($"'{requestRecord.request_time}',");
                    sql.Append($"'{requestRecord.step}',");
                    sql.Append($"'{requestRecord.user_id}',");
                    sql.Append($"now()");
                    sql.Append($",'{(requestRecord.return_script != null ? requestRecord.return_script.Replace("'", "''") : string.Empty)}'");
                    sql.Append(");");
                    await _context.MyExecuteSqlRawAsync2(sql);
                }
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "requestRecord error");
                throw new InvalidOperationException("requestRecord error");
            }
        }

    }


}