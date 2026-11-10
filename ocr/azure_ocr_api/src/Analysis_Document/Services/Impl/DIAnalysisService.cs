namespace azure_ocr_api.src.Analysis_Document.Services.Impl
{
    using System.Globalization;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Azure;
    using Azure.AI.DocumentIntelligence;
    using azure_ocr_api.src.Analysis_Document.DTOs;
    using azure_ocr_api.src.Analysis_Document.Respositories;
    using global::Analysis_Document.Models;
    using global::Analysis_Document.Utilities;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;

    public class DIAnalysisService : IDIAnalysisService
    {
        private readonly IMinioService _minioService;
        private readonly IConfiguration _configuration;
        private readonly ClientIDVerfify _clientIDVerfify;
        private readonly ILogger<DIAnalysisService> _logger;
        private readonly DIAnalysisDbHandle _dbHandle;
        private const string DefaultNullValue = "no_vaule";
        private readonly DataFormatting _dataFormatting;

        private static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }


        public DIAnalysisService(IMinioService minioService, IConfiguration configuration, ClientIDVerfify clientIDVerfify,
         ILogger<DIAnalysisService> logger, DIAnalysisDbHandle dbHandle, DataFormatting dataFormatting)
        {
            _minioService = minioService;
            _configuration = configuration;
            _clientIDVerfify = clientIDVerfify;
            _logger = logger;
            _dbHandle = dbHandle;
            _dataFormatting = dataFormatting;
        }

        /**
            * Retrieve detailed model information including fields and item fields based on the provided model info.
            * @param modelInfo The model information containing region, inv_type, com_model_id, etc.
            * @return An IActionResult containing the model details or an error message.
            */
        public async Task<IActionResult> GetModelInfo(ModelInfo modelInfo)
        {
            try
            {
                List<ModelInfo> modelInfoList = await _dbHandle.GetModelInfo(modelInfo);
                List<ModelFieldsTable> modelFieldsList = new List<ModelFieldsTable>();
                List<ModelFieldsTable> modelFieldsListReturn = new List<ModelFieldsTable>();
                List<ModelFieldsItemTable> modelFieldsDetailList = new List<ModelFieldsItemTable>();
                List<ModelFieldsItemTable> modelFieldsDetailListReturn = new List<ModelFieldsItemTable>();
                if (modelInfoList.Count > 0)
                {
                    foreach (var model in modelInfoList)
                    {
                        if (!string.IsNullOrEmpty(model.com_model_id))
                        {
                            modelFieldsList = await _dbHandle.GetModelFields(model.com_model_id);
                            if (modelFieldsList.Count > 0)
                            {
                                modelFieldsListReturn.AddRange(modelFieldsList);
                                foreach (var modelFields in modelFieldsList)
                                {
                                    if (modelFields.column_type == "array" && !string.IsNullOrEmpty(modelFields.model_id))
                                    {
                                        modelFieldsDetailList = await _dbHandle.GetModelItemFields(modelFields.model_id);
                                        if (modelFieldsDetailList.Count > 0)
                                        {
                                            modelFieldsDetailListReturn.AddRange(modelFieldsDetailList);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    return new JsonResult(ResultData.Success(modelInfoList, modelFieldsListReturn, modelFieldsDetailListReturn, "success"));
                }
                else
                {
                    return new JsonResult(ResultData.Fail(2005, "Model not exists"));
                }

            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
            * Retrieve a list of unique compose model IDs from the database.
            * @return An IActionResult containing the list of compose model IDs or an error message.
            */
        public async Task<IActionResult> GetComposeModelID()
        {
            List<ModelInfo> modelInfoList = new List<ModelInfo>();
            List<string> result = new List<string>();
            ModelInfo modelInfo = new ModelInfo();
            try
            {
                modelInfoList = await _dbHandle.GetModelInfo(modelInfo);
                if (modelInfoList.Count > 0)
                {
                    foreach (var model in modelInfoList)
                    {
                        if (model.com_model_id != null)
                        {
                            //如果model.com_model_id不存在於result中，則加入result
                            if (!result.Contains(model.com_model_id))
                            {
                                result.Add(model.com_model_id);
                            }
                        }
                    }
                }
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
            * Retrieve a list of unique model IDs associated with the given compose model ID.
            * @param composeModelId The compose model ID to filter model IDs.
            * @return An IActionResult containing the list of model IDs or an error message.
            */
        public async Task<IActionResult> GetModelID(string composeModelId)
        {
            try
            {
                List<ModelFieldsTable> modelFields = await _dbHandle.GetModelFields(composeModelId);
                List<string> result = new List<string>();
                result = modelFields.DistinctBy(x => x.model_id).Select(x => x.model_id).Where(id => id != null).ToList()!;
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
            * Retrieve column information for the specified table name.
            * @param table_name The name of the table to retrieve column information from.
            * @return An IActionResult containing the list of table columns or an error message.
            */

        public async Task<IActionResult> GetTableColumn(string table_name)
        {
            try
            {
                List<TableColumnsInfo> tableColumnsInfoList = await _dbHandle.GetTableColumnsInfo(table_name);
                if (tableColumnsInfoList.Count > 0)
                {
                    return new JsonResult(ResultData.Success(tableColumnsInfoList, "success"));
                }
                else
                {
                    return new JsonResult(ResultData.Fail(2005, "Table not exists"));
                }
            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
                    * Retrieve data from the specified table within the given time range.
                    * @param table_name The name of the table to retrieve data from.
                    * @param start_time The start time of the data retrieval range.
                    * @param end_time The end time of the data retrieval range.
                    * @return An IActionResult containing the list of table data or an error message.
                    */
        public async Task<IActionResult> GetTableData(string table_name, DateTime start_time, DateTime end_time)
        {
            try
            {
                List<Dictionary<string, object>> tableDataInfoList = await _dbHandle.GetTableDataInfo<Dictionary<string, object>>(table_name, start_time, end_time);
                if (tableDataInfoList.Count > 0)
                {
                    return new JsonResult(ResultData.Success(tableDataInfoList, "success"));
                }
                else
                {
                    return new JsonResult(ResultData.Success(tableDataInfoList, "no data found"));
                }
            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
                    * Check if a model with the specified information already exists in the database.
                    * If not, validate the model using Azure Document Intelligence and save its details.
                    * @param modelInfo The model information containing region, inv_type, com_model_id, etc.
                    * @param userId The ID of the user making the request.
                    * @return An IActionResult indicating success or failure of the operation.
                    */
        public async Task<IActionResult> CheckModelIdExists(ModelInfo modelInfo, string userId)
        {

            if (string.IsNullOrEmpty(modelInfo.key))
            {
                return new JsonResult(ResultData.Fail(2005, "Model key cannot be null or empty"));
            }
            AzureKeyCredential credential = new AzureKeyCredential(modelInfo.key);
            if (string.IsNullOrEmpty(modelInfo.endPoint))
            {
                return new JsonResult(ResultData.Fail(2005, "Endpoint cannot be null or empty"));
            }
            try
            {
                if (string.IsNullOrEmpty(modelInfo.client_id) || !_clientIDVerfify.VerifyClientIdAsync(modelInfo.client_id).Result)
                {
                    return new JsonResult(ResultData.Fail(2005, "client id error"));
                }
                ModelInfo modelInfo1 = await _dbHandle.CheckModelInfoExists(modelInfo.region, modelInfo.inv_type, modelInfo.com_model_id);
                if (modelInfo1 != null)
                {
                    return new JsonResult(ResultData.Success(2005, "Model already exists"));
                }

                DocumentIntelligenceAdministrationClient adminClient = new DocumentIntelligenceAdministrationClient(
                    new Uri(modelInfo.endPoint), credential);
                DocumentModelDetails documentModelDetails = await adminClient.GetModelAsync(modelInfo.com_model_id);
                List<ModelFields> modelFieldsList = new List<ModelFields>();
                List<ModelFieldsItemArray> modelFieldsDetailList = new List<ModelFieldsItemArray>();
                foreach (var docType in documentModelDetails.DocumentTypes)
                {
                    ModelFields modelFields = new ModelFields();
                    modelFields.api_version = documentModelDetails.ApiVersion;
                    modelFields.com_model_id = documentModelDetails.ModelId;
                    modelFields.com_model_name = documentModelDetails.Description;
                    Boolean isComposeModel = docType.Value.ModelId != null;
                    if (isComposeModel)
                    {
                        modelFields.model_id = docType.Value.ModelId;
                        modelFields.model_name = docType.Key;
                    }
                    else
                    {
                        modelFields.model_id = documentModelDetails.ModelId;
                        modelFields.model_name = documentModelDetails.Description;
                    }
                    if (modelFields.model_id.Length > 50)
                    {
                        return new JsonResult(ResultData.Fail(2014, modelFields.model_id + " length is greater than 50"));
                    }

                    List<ModelFieldsItems> modelFieldsItemsList = new List<ModelFieldsItems>();
                    foreach (var field in docType.Value.FieldSchema)
                    {
                        ModelFieldsItems modelFieldsItems = new ModelFieldsItems();
                        modelFieldsItems.column_name = field.Key;
                        modelFieldsItems.column_type = field.Value.FieldType.ToString();
                        modelFieldsItemsList.Add(modelFieldsItems);
                        if (field.Value.FieldType == DocumentFieldType.List)
                        {
                            ModelFieldsItemArray modelFieldsItemArray = new ModelFieldsItemArray();
                            modelFieldsItemArray.model_id = docType.Value.ModelId ?? documentModelDetails.ModelId ?? string.Empty;
                            modelFieldsItemArray.model_name = docType.Key;
                            modelFieldsItemArray.api_version = documentModelDetails.ApiVersion;
                            modelFieldsItemArray.column_name = field.Key;
                            List<ModelFieldsItemArrayList> modelFieldsItemArrayList = new List<ModelFieldsItemArrayList>();
                            foreach (var subField in field.Value.Items.Properties)
                            {
                                ModelFieldsItemArrayList modelFieldsItemArrayLists = new ModelFieldsItemArrayList();
                                modelFieldsItemArrayLists.column_name = subField.Key;
                                modelFieldsItemArrayLists.column_type = subField.Value.FieldType.ToString();
                                modelFieldsItemArrayList.Add(modelFieldsItemArrayLists);
                            }
                            modelFieldsItemArray.column_array = modelFieldsItemArrayList;
                            modelFieldsDetailList.Add(modelFieldsItemArray);
                        }
                    }
                    modelFields.model_fields = modelFieldsItemsList;
                    modelFieldsList.Add(modelFields);
                }
                await _dbHandle.SaveModelInfo(modelInfo);
                ModelFields modelFields1 = await _dbHandle.CheckModelFieldExistByComModelId(modelInfo.com_model_id);
                if (modelFields1 != null)
                {
                    return new JsonResult(ResultData.Success(modelFieldsList, modelFieldsDetailList, "Model already exists"));
                }
                else
                {
                    await _dbHandle.SaveModelField(modelFieldsList);
                    await _dbHandle.SaveItemField(modelFieldsDetailList);
                    //Boolean isExists = await _dbHandle.CheckTableExist(modelFieldsList?.FirstOrDefault()?.model_id ?? string.Empty);
                    //if (!isExists)
                    // {
                    await _dbHandle.CreateModelTable(modelFieldsList);
                    await _dbHandle.CreateModelConfidenceTable(modelFieldsList);
                    await _dbHandle.CreateModelItemTable(modelFieldsDetailList);
                    await _dbHandle.CreateModelConfidenceItemTable(modelFieldsDetailList);
                    //}
                    // else
                    //  {
                    //     return new JsonResult(ResultData.Success(modelFieldsList, modelFieldsDetailList, "Tables already exists"));
                    // }
                    return new JsonResult(ResultData.Success(modelFieldsList, modelFieldsDetailList, "success"));
                }
            }
            catch (Exception e)
            {
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
                    * Analyze the uploaded file using Azure Document Intelligence and return the extracted content.
                    * @param invoiceRequestInfo Information about the invoice request including clientId, invoiceRegion, and invoiceType.
                    * @param file The uploaded file to be analyzed.
                    * @param userId The ID of the user making the request.
                    * @return An IActionResult containing the analysis result or an error message.
                    */
        public async Task<IActionResult> AnalysisFile(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId)
        {
            RequestRecord requestRecord = new RequestRecord();
            string return_script = string.Empty;
            try
            {
                if (file == null)
                {
                    return new JsonResult(ResultData.Fail(2009, "File cannot be null or empty"));
                }
                requestRecord.request_time = DateTime.Now;
                requestRecord.file_name = file.FileName;
                requestRecord.file_id = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + RandomString(8);
                var fileType = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1).ToLower();
                if (fileType != "pdf" && fileType != "jpg" && fileType != "jpeg" && fileType != "tiff" && fileType != "jfif"
                    && fileType != "png" && fileType != "pjpeg" && fileType != "pjp" && fileType != "tif")
                {
                    requestRecord.step = "file_type_error";
                    return new JsonResult(ResultData.Fail(2010, "File type not supported."));
                }

                if (string.IsNullOrEmpty(invoiceRequestInfo.clientId) || !_clientIDVerfify.VerifyClientIdAsync(invoiceRequestInfo.clientId).Result)
                {
                    requestRecord.step = "client_id_error";
                    return new JsonResult(ResultData.Fail(2007, "ClientId is null or not exist."));
                }
                if (string.IsNullOrEmpty(invoiceRequestInfo.invoiceRegion)) // || string.IsNullOrEmpty(invoiceRequestInfo.invoiceType)
                {
                    requestRecord.step = "invoice_region_error";
                    return new JsonResult(ResultData.Fail(2011, "Invoice region cannot be null or empty."));
                }
                if (string.IsNullOrEmpty(invoiceRequestInfo.invoiceType))
                {
                    requestRecord.step = "invoice_type_error";
                    invoiceRequestInfo.invoiceType = "*";
                }
                requestRecord.request_region = invoiceRequestInfo.invoiceRegion;
                requestRecord.request_type = invoiceRequestInfo.invoiceType;
                requestRecord.request_clientid = invoiceRequestInfo.clientId;
                requestRecord.user_id = userId;

                ModelInfo modelInfo = await _dbHandle.GetModelInfo(invoiceRequestInfo.invoiceRegion, invoiceRequestInfo.invoiceType);
                if (modelInfo == null)
                {
                    requestRecord.step = "model_not_exist";
                    return new JsonResult(ResultData.Fail(2012, "Model not exists."));
                }
                requestRecord.com_model_id = modelInfo.com_model_id;

                AnalysisResult analysisResult = new AnalysisResult();
                List<AnalysisResultItem> analysisResultItems = new List<AnalysisResultItem>();
                AnalysisResult analysisResultReturn = new AnalysisResult();
                List<AnalysisResultItem> analysisResultItemsReturn = new List<AnalysisResultItem>();
                analysisResult.requesttime = DateTime.Now;
                Stream stream = file.OpenReadStream();
                analysisResult.ocr_start_time = DateTime.Now;
                AzureKeyCredential credential = new AzureKeyCredential(modelInfo.key ?? _configuration["Azure:Key"]);
                DocumentIntelligenceClient client = new DocumentIntelligenceClient(
                    new Uri(modelInfo.endPoint ?? _configuration["Azure:EndPoint"]), credential);

                BinaryData fileBinary = await BinaryData.FromStreamAsync(stream);
                AnalyzeDocumentOptions options = new AnalyzeDocumentOptions(
                    modelInfo.com_model_id,
                    fileBinary
                );
                Operation<AnalyzeResult> operation = null;
                try{
                  operation= await client.AnalyzeDocumentAsync(WaitUntil.Completed, options);
                }
                catch(Exception ex)//處理DI回傳的錯誤
                {                    
                    if(ex.Message.Contains("Content is not supported")){
                      _logger.LogError(ex.Message);
                      return new JsonResult(ResultData.Success("", "", "PDF file content is not supported"));
                    }
                }
                requestRecord.step = "ocr_completed";
                AnalyzeResult result = operation.Value;
                analysisResult.ocr_completed_time = DateTime.Now;
                analysisResult.com_model_id = result.ModelId;
                analysisResult.userid = userId;
                analysisResult.confidence = result.Documents[0].Confidence;
                analysisResult.ocr_content = result.Content;
                ModelFields modelFields = await _dbHandle.GetModelFieldsAsync(analysisResult.com_model_id, result.Documents[0].DocumentType);
                if (modelFields == null )
                {
                    if(invoiceRequestInfo.invoiceRegion == "TW") //台灣發票若無法辨識則先判斷為快遞費收據
                      analysisResult.model_id = "INV023_tw_delivery_001";
                }
                else
                  analysisResult.model_id = modelFields.model_id;
                analysisResult.file_id = requestRecord.file_id; //DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + RandomString(8);
                requestRecord.model_id = analysisResult.model_id;
                requestRecord.step = "get model_fields completed";
                for (int i = 0; i < result.Documents.Count; i++)
                {
                    AnalyzedDocument document = result.Documents[i];
                    List<TableColumnsInfo> tableColumnsInfoList = await _dbHandle.GetTableColumnsInfo(analysisResult.model_id);
                    tableColumnsInfoList.RemoveAll(x => x.column_name == "com_model_id" || x.column_name == "model_id"
                                || x.column_name == "savetime" || x.column_name == "requesttime"
                                || x.column_name == "ocr_start_time" || x.column_name == "ocr_completed_time"
                                || x.column_name == "minio_start_time" || x.column_name == "minio_completed_time"
                                || x.column_name == "userid" || x.column_name == "ocr_content"
                                || x.column_name == "confidence" || x.column_name == "minio_file_path"
                                || x.column_name == "file_id");
                    List<KeyValue> keyValues = new List<KeyValue>();
                    foreach (var tableColumnsInfo in tableColumnsInfoList)
                    {
                        KeyValue keyValue = new KeyValue();
                        keyValue.key = tableColumnsInfo.column_name;
                        //keyValue.keyType = tableColumnsInfo.data_type;
                        //將document.Fields中的key轉化爲小寫
                        var fieldsLowerCase = document.Fields.ToDictionary(k => k.Key.ToLower(), v => v.Value);

                        if (fieldsLowerCase.TryGetValue(tableColumnsInfo.column_name, out DocumentField field))
                        {
                            keyValue.keyType = field.FieldType.ToString();
                            if (tableColumnsInfo.data_type != "numeric" && tableColumnsInfo.data_type != "int4" && tableColumnsInfo.data_type != "text")
                            {
                                if (field.Content != null && field.Content.Trim().Length > 0)
                                {
                                    keyValue.value = field.Content.Replace(":", "").Replace("：", "");

                                    if (tableColumnsInfo.column_name == "sub_amount" || tableColumnsInfo.column_name == "tax_amount" ||
                                    tableColumnsInfo.column_name == "amount" || tableColumnsInfo.column_name == "oamount")
                                    {
                                        if (invoiceRequestInfo.invoiceRegion == "VN")
                                        {
                                            keyValue.value = Regex.Replace(keyValue.value ?? "", ",0+$", "");
                                        }
                                        //去除keyValue.value中的非數字和小數點字符
                                        keyValue.value = new string(keyValue.value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                                        //判斷keyvalue.value是否為數字
                                        //if (!double.TryParse(keyValue.value, out double parsedResult))
                                        //{
                                            //keyValue.value = String.Empty;
                                        //}
                                    }
                                    if (tableColumnsInfo.data_type == "date" || keyValue.keyType == "date")
                                    {
                                        DateTimeOffset? oriDateValue = field.ValueDate;
                                        if(oriDateValue.HasValue && oriDateValue.Value.Year.ToString().Length == 4 && !field.Content.Contains("年")){
                                            keyValue.value = oriDateValue.Value.Date.ToString("yyyy/MM/dd");
                                        }
                                        
                                        keyValue.value = keyValue.value.Replace(" ", "").Replace("\n", "/");
                                        
                                        try
                                        {
                                            //如果keyValue.Type為date類型，則轉化爲yyyy-MM-dd格式
                                            if (keyValue.keyType == "date" && DateTime.TryParse(keyValue.value, out DateTime dateValue))
                                            {
                                                keyValue.value = dateValue.ToString("yyyy-MM-dd");
                                            }
                                            if (keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日"))
                                            {
                                                //將keyValue.value轉化爲yyyy-MM-dd格式
                                                keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                            }
                                            else if (keyValue.value.Contains("/") || keyValue.value.Contains("-"))
                                            {
                                                //處理帶有T的時間格式,僅保留T前的部分
                                                if (keyValue.value.Contains("T"))
                                                {
                                                    keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf("T"));
                                                }
                                                //處理帶有時間的格式,僅保留空格前的部分
                                                if (keyValue.value.Contains(" "))
                                                {
                                                    keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf(" "));
                                                }
                                                //將keyValue.value轉化爲yyyy-MM-dd格式
                                                //因爲日期類型有很多，有沒有一個簡單有效的變化方式
                                                var formats = new[] { "yyyy/MM/dd", "MM/dd/yyyy", "dd/MM/yyyy",
                                                    "yyyy-MM-ddTHH:mm:ssZ","yyyy-MM-ddTHH:mm:ss","yyyy/MM/dd HH:mm:ss",
                                                     "MM/dd/yyyy HH:mm:ss","MM/dd/yyyyTHH:mm:ss","dd/MM/yyyyTHH:mm:ss",
                                                     "yyyy年MM月dd日", "yyyy-MM-dd HH:mm:ss",
                                                        "yyyyMMdd",
                                                        "yyyyMMddHHmmss",   "yyyy-MM-ddTHH:mm:ss.fffZ",
                                                        "yyyy-MM-ddTHH:mm:ss.fff",
                                                        "yyyyMMddHHmmssfff",
                                                        "yyyyMMddHHmmssfffZ",
                                                        "yyyy-MM-dd"
                                                     };
                                                DateTime dt;
                                                bool parsed = false;
                                                foreach (var format in formats)
                                                {
                                                    if (DateTime.TryParseExact(keyValue.value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                    {
                                                        keyValue.value = dt.ToString("yyyy-MM-dd");
                                                        parsed = true;
                                                        break;
                                                    }
                                                }
                                                if (!parsed)
                                                {
                                                    keyValue.value = String.Empty;
                                                }
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            keyValue.value = String.Empty;
                                        }
                                        //   keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                    }
                                    else if ((keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日")) ||
                                     tableColumnsInfo.column_name == "invoice_date" || tableColumnsInfo.column_name == "invoicedate")
                                    {
                                        keyValue.value = keyValue.value.Replace(" ", "");
                                        try
                                        {
                                            if (keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日"))
                                            {
                                                keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                            }
                                            else if (keyValue.value.Contains("/") || keyValue.value.Contains("-"))
                                            {
                                                //處理帶有T的時間格式,僅保留T前的部分
                                                if (keyValue.value.Contains("T"))
                                                {
                                                    keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf("T"));
                                                }
                                                //處理帶有時間的格式,僅保留空格前的部分
                                                if (keyValue.value.Contains(" "))
                                                {
                                                    keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf(" "));
                                                }

                                                //將keyValue.value轉化爲yyyy-MM-dd格式
                                                var formats = new[] { "yyyy/MM/dd", "MM/dd/yyyy", "dd/MM/yyyy",
                                                    "yyyy-MM-ddTHH:mm:ssZ","yyyy-MM-ddTHH:mm:ss","yyyy/MM/ddTHHmmss",
                                                    "yyyy-MM-dd HH:mm:ssZ","yyyy-MM-dd HH:mm:ss","yyyy/MM/dd HH:mm:ss",
                                                     "MM/dd/yyyy HH:mm:ss","MM/dd/yyyyTHH:mm:ss","dd/MM/yyyyTHH:mm:ss",
                                                     "yyyy年MM月dd日", "yyyy-MM-dd HH:mm:ss",
                                                        "yyyyMMdd",
                                                        "yyyyMMddHHmmss",   "yyyy-MM-ddTHH:mm:ss.fffZ",
                                                        "yyyy-MM-ddTHH:mm:ss.fff",
                                                        "yyyyMMddHHmmssfff",
                                                        "yyyyMMddHHmmssfffZ",
                                                        "yyyy-MM-dd"
                                                     };
                                                DateTime dt;
                                                bool parsed = false;
                                                foreach (var format in formats)
                                                {
                                                    if (DateTime.TryParseExact(keyValue.value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                    {
                                                        keyValue.value = dt.ToString("yyyy-MM-dd");
                                                        parsed = true;
                                                        break;
                                                    }
                                                }
                                                if (!parsed)
                                                {
                                                    keyValue.value = keyValue.value;
                                                }
                                            }


                                        }
                                        catch (Exception e)
                                        {
                                            keyValue.value = String.Empty;
                                        }
                                    }
                                    keyValue.confidence = field.Confidence;
                                }
                                else
                                {
                                    keyValue.value = DefaultNullValue;
                                    keyValue.confidence = (double)(field.Confidence ?? 0.0f);
                                }
                            }
                            else if (tableColumnsInfo.data_type == "text" && tableColumnsInfo.column_name != "ocr_content")
                            {
                                List<TableColumnsInfo> detailTableColumnsInfoList = await _dbHandle.GetTableColumnsInfo(analysisResult.model_id + "_" + tableColumnsInfo.column_name);
                                detailTableColumnsInfoList.RemoveAll(x => x.column_name == "com_model_id" || x.column_name == "model_id"
                                                        || x.column_name == "savetime" || x.column_name == "requesttime"
                                                        || x.column_name == "ocr_start_time" || x.column_name == "ocr_completed_time"
                                                        || x.column_name == "minio_start_time" || x.column_name == "minio_completed_time"
                                                        || x.column_name == "userid" || x.column_name == "ocr_content" || x.column_name == "confidence"
                                                        || x.column_name == "file_id");
                                keyValue.value = "array";
                                keyValue.confidence = field.Confidence;
                                var detailItems = field.ValueList;
                                for (int j = 0; j < detailItems.Count; j++)
                                {
                                    AnalysisResultItem analysisResultItem = new AnalysisResultItem();
                                    analysisResultItem.model_id = analysisResult.model_id;
                                    analysisResultItem.content_name = tableColumnsInfo.column_name;
                                    analysisResultItem.file_id = analysisResult.file_id;
                                    List<KeyValue> detailKeyValues = new List<KeyValue>();
                                    DocumentField item = detailItems[j];
                                    foreach (var detailTableColumnsInfo in detailTableColumnsInfoList)
                                    {
                                        KeyValue detailKeyValue = new KeyValue();
                                        detailKeyValue.key = detailTableColumnsInfo.column_name;
                                        detailKeyValue.keyType = detailTableColumnsInfo.data_type;
                                        //將item.ValueDictionary中的key轉化爲小寫
                                        var itemLowerCase = item.ValueDictionary.ToDictionary(k => k.Key.ToLower(), v => v.Value);
                                        if (!string.IsNullOrEmpty(detailTableColumnsInfo.column_name) && itemLowerCase.TryGetValue(detailTableColumnsInfo.column_name, out DocumentField item_name_field))
                                        {
                                            if (detailTableColumnsInfo.data_type != "numeric" && detailTableColumnsInfo.data_type != "int4")
                                            {
                                                if (item_name_field.Content != null && item_name_field.Content.Trim().Length > 0)
                                                {
                                                    detailKeyValue.value = item_name_field.Content.Replace(":", "").Replace("：", "");
                                                    if (detailTableColumnsInfo.data_type == "date")
                                                    {
                                                        detailKeyValue.value = detailKeyValue.value.Replace(" ", "");
                                                        try
                                                        {
                                                            if (detailKeyValue.value.Contains("年") && detailKeyValue.value.Contains("月") && detailKeyValue.value.Contains("日"))
                                                            {
                                                                //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                                detailKeyValue.value = DateTime.ParseExact(detailKeyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                                            }
                                                            else if (detailKeyValue.value.Contains("/"))
                                                            {
                                                                //處理帶有T的時間格式,僅保留T前的部分
                                                                if (detailKeyValue.value.Contains("T"))
                                                                {
                                                                    detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf("T"));
                                                                }
                                                                //處理帶有時間的格式,僅保留空格前的部分
                                                                if (detailKeyValue.value.Contains(" "))
                                                                {
                                                                    detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf(" "));
                                                                }
                                                                //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                                if (DateTime.TryParseExact(detailKeyValue.value, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1))
                                                                    detailKeyValue.value = dt1.ToString("yyyy-MM-dd");
                                                                else if (DateTime.TryParseExact(detailKeyValue.value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                                                                    detailKeyValue.value = dt2.ToString("yyyy-MM-dd");
                                                                else if (DateTime.TryParseExact(detailKeyValue.value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                                                                    detailKeyValue.value = dt3.ToString("yyyy-MM-dd");
                                                                else
                                                                    detailKeyValue.value = String.Empty;
                                                            }
                                                        }
                                                        catch (Exception e)
                                                        {
                                                            detailKeyValue.value = String.Empty;
                                                        }
                                                    }
                                                    else if ((detailKeyValue.value.Contains("年") && detailKeyValue.value.Contains("月") && detailKeyValue.value.Contains("日") ||
                                                    tableColumnsInfo.column_name == "invoice_date" || tableColumnsInfo.column_name == "invoicedate"))
                                                    {
                                                        detailKeyValue.value = detailKeyValue.value.Replace(" ", "");
                                                        try
                                                        {
                                                            if (detailKeyValue.value.Contains("年") && detailKeyValue.value.Contains("月") && detailKeyValue.value.Contains("日"))
                                                            {
                                                                //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                                detailKeyValue.value = DateTime.ParseExact(detailKeyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                                            }
                                                            else if (detailKeyValue.value.Contains("/"))
                                                            {
                                                                //處理帶有T的時間格式,僅保留T前的部分
                                                                if (detailKeyValue.value.Contains("T"))
                                                                {
                                                                    detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf("T"));
                                                                }
                                                                //處理帶有時間的格式,僅保留空格前的部分
                                                                if (detailKeyValue.value.Contains(" "))
                                                                {
                                                                    detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf(" "));
                                                                }
                                                                //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                                if (DateTime.TryParseExact(detailKeyValue.value, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1))
                                                                    detailKeyValue.value = dt1.ToString("yyyy-MM-dd");
                                                                else if (DateTime.TryParseExact(detailKeyValue.value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                                                                    detailKeyValue.value = dt2.ToString("yyyy-MM-dd");
                                                                else if (DateTime.TryParseExact(detailKeyValue.value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                                                                    detailKeyValue.value = dt3.ToString("yyyy-MM-dd");
                                                                else
                                                                    detailKeyValue.value = String.Empty;
                                                            }
                                                        }
                                                        catch (Exception e)
                                                        {
                                                            detailKeyValue.value = String.Empty;
                                                        }
                                                    }
                                                    detailKeyValue.confidence = item_name_field.Confidence;
                                                }
                                                else
                                                {
                                                    detailKeyValue.value = DefaultNullValue;
                                                    detailKeyValue.confidence = (double)(item_name_field.Confidence ?? 0.0f);
                                                }
                                            }
                                            else
                                            {
                                                detailKeyValue.value = item_name_field.ValueDouble.HasValue ? item_name_field.ValueDouble.Value.ToString() : "0.0";
                                                detailKeyValue.confidence = item_name_field.Confidence.HasValue ? (double)item_name_field.Confidence.Value : 0.0;
                                            }
                                        }
                                        else
                                        {
                                            if (detailTableColumnsInfo.data_type != "numeric" && detailTableColumnsInfo.data_type != "int4")
                                            {
                                                detailKeyValue.value = DefaultNullValue;
                                                detailKeyValue.confidence = 0.0f;
                                            }
                                            else
                                            {
                                                detailKeyValue.value = "0.0";
                                                detailKeyValue.confidence = 0.0f;
                                            }
                                        }
                                        detailKeyValues.Add(detailKeyValue);
                                        analysisResultItem.key_value = detailKeyValues;
                                    }
                                    analysisResultItems.Add(analysisResultItem);
                                }
                            }
                            else
                            {
                                keyValue.value = field.ValueDouble.HasValue ? field.ValueDouble.Value.ToString() : (field.Content ?? "0.0");
                                //去除keyValue.value中的非數字和小數點字符
                                keyValue.value = new string(keyValue.value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                                keyValue.confidence = field.Confidence.HasValue ? (double)field.Confidence.Value : 0.0;
                            }
                        }
                        else
                        {
                            if (keyValue.keyType == "numeric" || keyValue.keyType == "int4")
                            {
                                keyValue.value = "0.0";
                                keyValue.confidence = 0.0f;
                            }
                            else
                            {
                                keyValue.value = DefaultNullValue;
                                keyValue.confidence = 0.0f;
                            }
                        }
                        keyValues.Add(keyValue);
                    }
                    analysisResult.analysis_result = keyValues;
                }
                requestRecord.step = "get analysis result completed";
                string yearMonth = DateTime.UtcNow.ToString("yyyyMM");
                analysisResult.minio_file_path = "https://" + _configuration["Minio:Endpoint"] + "/" + _configuration["Minio:BucketName"] + "/" + yearMonth + "/OCR/" +
                analysisResult.model_id + "/" + analysisResult.file_id + "_" + file.FileName;
                analysisResult.minio_start_time = DateTime.Now;
                await _minioService.UploadFileAsync(yearMonth + "/OCR/" + analysisResult.model_id + "/" + analysisResult.file_id + "_" + file.FileName, file);
                analysisResult.minio_completed_time = DateTime.Now;
                requestRecord.step = "minio_upload_completed";
                //暫時取消資料落地2025.09.15
                /*await _dbHandle.SaveAnalysisResult(analysisResult);
                await _dbHandle.SaveAnalysisResultConfidence(analysisResult);
                foreach (var analysisItem in analysisResultItems)
                {
                    await _dbHandle.SaveAnalysisResultItems(analysisItem);
                    await _dbHandle.SaveAnalysisResultItemsConfidence(analysisItem);
                }*/
                //將analysisResult中key_name是invoiceid轉化爲invoice_id
                if (analysisResult.analysis_result == null || analysisResult.analysis_result.Count == 0)
                {
                    requestRecord.step = "analysis result is empty";
                    return new JsonResult(ResultData.Fail(2013, "Analysis result is empty"));
                }
                foreach (var keyValue in analysisResult.analysis_result)
                {
                    if (keyValue.key == "invoicedate")
                    {
                        keyValue.key = "invoice_date";
                    }
                    if (keyValue.key == "invoiceid")
                    {
                        keyValue.key = "invoice_id";
                    }
                    if (keyValue.key == "invoicetotal")
                    {
                        keyValue.key = "amount";
                    }
                }
                List<KeyValueFormatted> formattedResult = new List<KeyValueFormatted>();
                if (!string.IsNullOrEmpty(analysisResult.model_id))
                {
                    formattedResult = await _dataFormatting.DoDataFormatting(analysisResult.model_id, analysisResult.analysis_result);
                }
                analysisResultReturn = analysisResult;
                //將formattedResult中的newKey和newValue轉化爲key和value
                List<KeyValue> analysisResultFormatted = new List<KeyValue>();
                foreach (var item in formattedResult)
                {
                    KeyValue keyValue = new KeyValue();
                    keyValue.key = item.newKey ?? item.key;
                    keyValue.value = item.newValue ?? item.value;
                    keyValue.confidence = item.confidence;
                    keyValue.keyType = item.keyType;
                    analysisResultFormatted.Add(keyValue);
                }
                analysisResultReturn.analysis_result = analysisResultFormatted;

                List<KeyValueFormatted> analysisResultItemsFormatted = new List<KeyValueFormatted>();
                analysisResultItemsFormatted = await _dataFormatting.DoDataFormatting(
                    analysisResult.model_id,
                    (analysisResultItems ?? new List<AnalysisResultItem>()).SelectMany(x => x.key_value ?? new List<KeyValue>()).ToList()
                );
                List<AnalysisResultItem> analysisResultItemsFormattedReturn = new List<AnalysisResultItem>();
                foreach (var item in analysisResultItemsFormatted)
                {
                    AnalysisResultItem analysisResultItem = new AnalysisResultItem();
                    analysisResultItem.model_id = analysisResult.model_id;
                    analysisResultItem.content_name = item.key;
                    analysisResultItem.file_id = analysisResult.file_id;
                    analysisResultItem.key_value = new List<KeyValue>();
                    KeyValue keyValue = new KeyValue();
                    keyValue.key = item.newKey ?? item.key;
                    keyValue.value = item.newValue ?? item.value;
                    keyValue.confidence = item.confidence;
                    keyValue.keyType = item.keyType;
                    analysisResultItem.key_value.Add(keyValue);
                    analysisResultItemsFormattedReturn.Add(analysisResultItem);
                }
                analysisResultItemsReturn = analysisResultItemsFormattedReturn;

                requestRecord.step = "all completed";
                //return new JsonResult(ResultData.Success(analysisResult, analysisResultItems, "success"));
                return_script = System.Text.Json.JsonSerializer.Serialize(
                    ResultData.Success(analysisResultReturn, analysisResultItemsReturn, "success"),
                    new System.Text.Json.JsonSerializerOptions
                    {
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        WriteIndented = false
                    }
                );
                requestRecord.return_script = return_script;
                return new JsonResult(ResultData.Success(analysisResultReturn, analysisResultItemsReturn, "success"));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "AnalysisFile error");
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
            finally
            {
                // Save the request record regardless of success or failure
                requestRecord.save_time = DateTime.Now;
                await _dbHandle.SaveRequestRecord(requestRecord);
            }
        }

        public async Task<IActionResult> AnalysisFileDirect(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId)
        {
            RequestRecord requestRecord = new RequestRecord();
            string return_script = string.Empty;
            try
            {
                if (file == null)
                {
                    return new JsonResult(ResultData.Fail(2009, "File cannot be null or empty"));
                }
                requestRecord.request_time = DateTime.Now;
                requestRecord.file_name = file.FileName;
                requestRecord.file_id = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + RandomString(8);
                var fileType = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1).ToLower();
                if (fileType != "pdf" && fileType != "jpg" && fileType != "jpeg" && fileType != "tiff" && fileType != "jfif"
                    && fileType != "png" && fileType != "pjpeg" && fileType != "pjp" && fileType != "tif")
                {
                    requestRecord.step = "file_type_error";
                    return new JsonResult(ResultData.Fail(2010, "File type not supported."));
                }

                if (string.IsNullOrEmpty(invoiceRequestInfo.clientId) || !_clientIDVerfify.VerifyClientIdAsync(invoiceRequestInfo.clientId).Result)
                {
                    requestRecord.step = "client_id_error";
                    return new JsonResult(ResultData.Fail(2007, "ClientId is null or not exist."));
                }
                if (string.IsNullOrEmpty(invoiceRequestInfo.invoiceRegion)) // || string.IsNullOrEmpty(invoiceRequestInfo.invoiceType)
                {
                    requestRecord.step = "invoice_region_error";
                    return new JsonResult(ResultData.Fail(2011, "Invoice region cannot be null or empty."));
                }
                if (string.IsNullOrEmpty(invoiceRequestInfo.invoiceType))
                {
                    requestRecord.step = "invoice_type_error";
                    invoiceRequestInfo.invoiceType = "*";
                }
                requestRecord.request_region = invoiceRequestInfo.invoiceRegion;
                requestRecord.request_type = invoiceRequestInfo.invoiceType;
                requestRecord.request_clientid = invoiceRequestInfo.clientId;
                requestRecord.user_id = userId;

                ModelInfo modelInfo = await _dbHandle.GetModelInfo(invoiceRequestInfo.invoiceRegion, invoiceRequestInfo.invoiceType);
                if (modelInfo == null)
                {
                    requestRecord.step = "model_not_exist";
                    return new JsonResult(ResultData.Fail(2012, "Model not exists."));
                }
                requestRecord.com_model_id = modelInfo.com_model_id;

                AnalysisResult analysisResult = new AnalysisResult();
                List<AnalysisResultItem> analysisResultItems = new List<AnalysisResultItem>();
                AnalysisResult analysisResultReturn = new AnalysisResult();
                List<AnalysisResultItem> analysisResultItemsReturn = new List<AnalysisResultItem>();
                analysisResult.requesttime = DateTime.Now;
                Stream stream = file.OpenReadStream();
                analysisResult.ocr_start_time = DateTime.Now;
                AzureKeyCredential credential = new AzureKeyCredential(modelInfo.key ?? _configuration["Azure:Key"]);
                DocumentIntelligenceClient client = new DocumentIntelligenceClient(
                    new Uri(modelInfo.endPoint ?? _configuration["Azure:EndPoint"]), credential);

                BinaryData fileBinary = await BinaryData.FromStreamAsync(stream);
                AnalyzeDocumentOptions options = new AnalyzeDocumentOptions(
                    modelInfo.com_model_id,
                    fileBinary
                );
                Operation<AnalyzeResult> operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed,
                    options);
                requestRecord.step = "ocr_completed";
                AnalyzeResult result = operation.Value;
                analysisResult.ocr_completed_time = DateTime.Now;
                analysisResult.com_model_id = result.ModelId;
                analysisResult.userid = userId;
                analysisResult.confidence = result.Documents[0].Confidence;
                analysisResult.ocr_content = result.Content;
                List<KeyValue> keyValues = new List<KeyValue>();
                // ModelFields modelFields = await _dbHandle.GetModelFieldsAsync(analysisResult.com_model_id, result.Documents[0].DocumentType);
                // ModelFields modelFields = await GetModelFields(modelInfo, result.Documents[0].DocumentType);
                analysisResult.model_id = result.Documents[0].DocumentType;
                analysisResult.file_id = requestRecord.file_id; //DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + RandomString(8);
                requestRecord.model_id = analysisResult.model_id;
                requestRecord.step = "get model_fields completed";
                for (int i = 0; i < result.Documents.Count; i++)
                {
                    AnalyzedDocument document = result.Documents[i];
                    //循環遍歷document.Fields
                    foreach (var field in document.Fields)
                    {
                        KeyValue keyValue = new KeyValue();
                        keyValue.key = field.Key;
                        keyValue.value = field.Value.Content;
                        keyValue.keyType = field.Value.FieldType.ToString();
                        System.Diagnostics.Debug.WriteLine($"Processing field: {keyValue.key} of type {keyValue.keyType}");
                        if (keyValue.keyType != "number" && keyValue.keyType != "currency" && keyValue.keyType != "array")
                        {
                            if (keyValue.value != null && keyValue.value.Trim().Length > 0)
                            {
                                keyValue.value = keyValue.value.Replace(":", "").Replace("：", "");

                                if (keyValue.key == "sub_amount" || keyValue.key == "tax_amount" ||
                                keyValue.key == "amount" || keyValue.key == "oamount")
                                {
                                    //去除keyValue.value中的非數字和小數點字符
                                    keyValue.value = new string(keyValue.value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                                    //判斷keyvalue.value是否為數字
                                    if (!double.TryParse(keyValue.value, out double parsedResult))
                                    {
                                        keyValue.value = String.Empty;
                                    }
                                }
                                if (keyValue.keyType == "date")
                                {
                                    keyValue.value = keyValue.value.Replace(" ", "");
                                    try
                                    {
                                        //如果keyValue.Type為date類型，則轉化爲yyyy-MM-dd格式
                                        if (keyValue.keyType == "date" && DateTime.TryParse(keyValue.value, out DateTime dateValue))
                                        {
                                            keyValue.value = dateValue.ToString("yyyy-MM-dd");
                                        }
                                        if (keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日"))
                                        {
                                            //將keyValue.value轉化爲yyyy-MM-dd格式
                                            keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                        }
                                        else if (keyValue.value.Contains("/") || keyValue.value.Contains("-"))
                                        {
                                            //處理帶有T的時間格式,僅保留T前的部分
                                            if (keyValue.value.Contains("T"))
                                            {
                                                keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf("T"));
                                            }
                                            //處理帶有時間的格式,僅保留空格前的部分
                                            if (keyValue.value.Contains(" "))
                                            {
                                                keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf(" "));
                                            }
                                            //將keyValue.value轉化爲yyyy-MM-dd格式
                                            //因爲日期類型有很多，有沒有一個簡單有效的變化方式
                                            var formats = new[] { "yyyy/MM/dd", "MM/dd/yyyy", "dd/MM/yyyy",
                                                    "yyyy-MM-ddTHH:mm:ssZ","yyyy-MM-ddTHH:mm:ss","yyyy/MM/dd HH:mm:ss",
                                                     "MM/dd/yyyy HH:mm:ss","MM/dd/yyyyTHH:mm:ss","dd/MM/yyyyTHH:mm:ss",
                                                     "yyyy年MM月dd日", "yyyy-MM-dd HH:mm:ss",
                                                        "yyyyMMdd",
                                                        "yyyyMMddHHmmss",   "yyyy-MM-ddTHH:mm:ss.fffZ",
                                                        "yyyy-MM-ddTHH:mm:ss.fff",
                                                        "yyyyMMddHHmmssfff",
                                                        "yyyyMMddHHmmssfffZ",
                                                        "yyyy-MM-dd"
                                                     };
                                            DateTime dt;
                                            bool parsed = false;
                                            foreach (var format in formats)
                                            {
                                                if (DateTime.TryParseExact(keyValue.value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                {
                                                    keyValue.value = dt.ToString("yyyy-MM-dd");
                                                    parsed = true;
                                                    break;
                                                }
                                            }
                                            if (!parsed)
                                            {
                                                keyValue.value = String.Empty;
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        keyValue.value = String.Empty;
                                    }
                                    //   keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                }
                            }
                            else
                            {
                                keyValue.value = DefaultNullValue;
                                keyValue.confidence = (double)(field.Value.Confidence ?? 0.0f);
                            }
                        }
                        else if (keyValue.value != null && ((keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日")) ||
                         keyValue.key == "invoice_date" || keyValue.key == "invoicedate"))
                        {
                            keyValue.value = keyValue.value.Replace(" ", "");
                            try
                            {
                                if (keyValue.value.Contains("年") && keyValue.value.Contains("月") && keyValue.value.Contains("日"))
                                {
                                    keyValue.value = DateTime.ParseExact(keyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                }
                                else if (keyValue.value.Contains("/") || keyValue.value.Contains("-"))
                                {
                                    //處理帶有T的時間格式,僅保留T前的部分
                                    if (keyValue.value.Contains("T"))
                                    {
                                        keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf("T"));
                                    }
                                    //處理帶有時間的格式,僅保留空格前的部分
                                    if (keyValue.value.Contains(" "))
                                    {
                                        keyValue.value = keyValue.value.Substring(0, keyValue.value.IndexOf(" "));
                                    }

                                    //將keyValue.value轉化爲yyyy-MM-dd格式
                                    var formats = new[] { "yyyy/MM/dd", "MM/dd/yyyy", "dd/MM/yyyy",
                                                    "yyyy-MM-ddTHH:mm:ssZ","yyyy-MM-ddTHH:mm:ss","yyyy/MM/ddTHHmmss",
                                                    "yyyy-MM-dd HH:mm:ssZ","yyyy-MM-dd HH:mm:ss","yyyy/MM/dd HH:mm:ss",
                                                     "MM/dd/yyyy HH:mm:ss","MM/dd/yyyyTHH:mm:ss","dd/MM/yyyyTHH:mm:ss",
                                                     "yyyy年MM月dd日", "yyyy-MM-dd HH:mm:ss",
                                                        "yyyyMMdd",
                                                        "yyyyMMddHHmmss",   "yyyy-MM-ddTHH:mm:ss.fffZ",
                                                        "yyyy-MM-ddTHH:mm:ss.fff",
                                                        "yyyyMMddHHmmssfff",
                                                        "yyyyMMddHHmmssfffZ",
                                                        "yyyy-MM-dd"
                                                     };
                                    DateTime dt;
                                    bool parsed = false;
                                    foreach (var format in formats)
                                    {
                                        if (DateTime.TryParseExact(keyValue.value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                        {
                                            keyValue.value = dt.ToString("yyyy-MM-dd");
                                            parsed = true;
                                            break;
                                        }
                                    }
                                    if (!parsed)
                                    {
                                        keyValue.value = String.Empty;
                                    }
                                }


                            }
                            catch (Exception e)
                            {
                                keyValue.value = String.Empty;
                            }
                            keyValue.confidence = field.Value.Confidence;
                        }
                        else if (keyValue.keyType == "array" && keyValue.keyType != "ocr_content")
                        {

                            keyValue.value = "array";
                            keyValue.confidence = field.Value.Confidence;
                            var detailItems = field.Value.ValueList;
                            AnalysisResultItem analysisResultItem = new AnalysisResultItem();
                            analysisResultItem.model_id = analysisResult.model_id;
                            analysisResultItem.content_name = field.Key;
                            analysisResultItem.file_id = analysisResult.file_id;
                            List<KeyValue> detailKeyValues = new List<KeyValue>();
                            for (int j = 0; j < detailItems.Count; j++)
                            {
                                DocumentField item = detailItems[j];
                                foreach (var detail in item.ValueDictionary)
                                {
                                    KeyValue detailKeyValue = new KeyValue();
                                    detailKeyValue.key = detail.Key;
                                    detailKeyValue.keyType = detail.Value.FieldType.ToString();
                                    if (detail.Value.FieldType != "number" && detail.Value.FieldType != "currency")
                                    {
                                        if (detail.Value.Content != null && detail.Value.Content.Trim().Length > 0)
                                        {
                                            detailKeyValue.value = detail.Value.Content.Replace(":", "").Replace("：", "");
                                            if (detail.Value.FieldType == "date")
                                            {
                                                detailKeyValue.value = detailKeyValue.value.Replace(" ", "");
                                                try
                                                {
                                                    if (detailKeyValue.value.Contains("年") && detailKeyValue.value.Contains("月") && detailKeyValue.value.Contains("日"))
                                                    {
                                                        //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                        detailKeyValue.value = DateTime.ParseExact(detailKeyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                                    }
                                                    else if (detailKeyValue.value.Contains("/"))
                                                    {
                                                        //處理帶有T的時間格式,僅保留T前的部分
                                                        if (detailKeyValue.value.Contains("T"))
                                                        {
                                                            detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf("T"));
                                                        }
                                                        //處理帶有時間的格式,僅保留空格前的部分
                                                        if (detailKeyValue.value.Contains(" "))
                                                        {
                                                            detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf(" "));
                                                        }
                                                        //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                        if (DateTime.TryParseExact(detailKeyValue.value, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1))
                                                            detailKeyValue.value = dt1.ToString("yyyy-MM-dd");
                                                        else if (DateTime.TryParseExact(detailKeyValue.value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                                                            detailKeyValue.value = dt2.ToString("yyyy-MM-dd");
                                                        else if (DateTime.TryParseExact(detailKeyValue.value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                                                            detailKeyValue.value = dt3.ToString("yyyy-MM-dd");
                                                        else
                                                            detailKeyValue.value = String.Empty;
                                                    }
                                                }
                                                catch (Exception e)
                                                {
                                                    detailKeyValue.value = String.Empty;
                                                }
                                            }
                                            else if ((detail.Value.Content != null && detail.Value.Content.Contains("年") && detail.Value.Content.Contains("月") && detail.Value.Content.Contains("日") ||
                                            detail.Value.FieldType == "invoice_date" || detail.Value.FieldType == "invoicedate"))
                                            {
                                                detailKeyValue.value = detailKeyValue.value.Replace(" ", "");
                                                try
                                                {
                                                    if (detailKeyValue.value.Contains("年") && detailKeyValue.value.Contains("月") && detailKeyValue.value.Contains("日"))
                                                    {
                                                        //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                        detailKeyValue.value = DateTime.ParseExact(detailKeyValue.value, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                                                    }
                                                    else if (detailKeyValue.value.Contains("/"))
                                                    {
                                                        //處理帶有T的時間格式,僅保留T前的部分
                                                        if (detailKeyValue.value.Contains("T"))
                                                        {
                                                            detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf("T"));
                                                        }
                                                        //處理帶有時間的格式,僅保留空格前的部分
                                                        if (detailKeyValue.value.Contains(" "))
                                                        {
                                                            detailKeyValue.value = detailKeyValue.value.Substring(0, detailKeyValue.value.IndexOf(" "));
                                                        }
                                                        //將detailKeyValue.value轉化爲yyyy-MM-dd格式
                                                        if (DateTime.TryParseExact(detailKeyValue.value, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1))
                                                            detailKeyValue.value = dt1.ToString("yyyy-MM-dd");
                                                        else if (DateTime.TryParseExact(detailKeyValue.value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                                                            detailKeyValue.value = dt2.ToString("yyyy-MM-dd");
                                                        else if (DateTime.TryParseExact(detailKeyValue.value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                                                            detailKeyValue.value = dt3.ToString("yyyy-MM-dd");
                                                        else
                                                            detailKeyValue.value = String.Empty;
                                                    }
                                                }
                                                catch (Exception e)
                                                {
                                                    detailKeyValue.value = String.Empty;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            detailKeyValue.value = DefaultNullValue;
                                            detailKeyValue.confidence = (double)(detail.Value.Confidence ?? 0.0f);
                                        }
                                    }else
                                    {
                                        detailKeyValue.value = detail.Value.ValueDouble.HasValue ? detail.Value.ValueDouble.Value.ToString() : (detail.Value.Content ?? "0.0");
                                        //去除keyValue.value中的非數字和小數點字符
                                        detailKeyValue.value = new string(detailKeyValue.value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                                        //判斷keyvalue.value是否為數字
                                        if (!double.TryParse(detailKeyValue.value, out double parsedResult))
                                        {
                                            detailKeyValue.value = "0.0";
                                        }
                                        detailKeyValue.confidence = detail.Value.Confidence.HasValue ? (double)detail.Value.Confidence.Value : 0.0;
                                    }
                                    detailKeyValue.confidence = detail.Value.Confidence;
                                    detailKeyValues.Add(detailKeyValue);
                                }

                            }
                            analysisResultItem.key_value = detailKeyValues;
                            analysisResultItems.Add(analysisResultItem);
                        }
                        else
                        {
                            keyValue.value = field.Value.ValueDouble.HasValue ? field.Value.ValueDouble.Value.ToString() : (field.Value.Content ?? "0.0");
                            //去除keyValue.value中的非數字和小數點字符
                            keyValue.value = new string(keyValue.value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                            keyValue.confidence = field.Value.Confidence.HasValue ? (double)field.Value.Confidence.Value : 0.0;
                        }
                        keyValue.confidence = field.Value.Confidence;
                        keyValues.Add(keyValue);
                    }
                    analysisResult.analysis_result = keyValues;
                }
                requestRecord.step = "get analysis result completed";
                string yearMonth = DateTime.UtcNow.ToString("yyyyMM");
                analysisResult.minio_file_path = "https://" + _configuration["Minio:Endpoint"] + "/" + _configuration["Minio:BucketName"] + "/" + yearMonth + "/OCR/" +
                analysisResult.model_id + "/" + analysisResult.file_id + "_" + file.FileName;
                analysisResult.minio_start_time = DateTime.Now;
                await _minioService.UploadFileAsync(yearMonth + "/OCR/" + analysisResult.model_id + "/" + analysisResult.file_id + "_" + file.FileName, file);
                analysisResult.minio_completed_time = DateTime.Now;
                requestRecord.step = "minio_upload_completed";
                //將analysisResult中key_name是invoiceid轉化爲invoice_id
                if (analysisResult.analysis_result == null || analysisResult.analysis_result.Count == 0)
                {
                    requestRecord.step = "analysis result is empty";
                    return new JsonResult(ResultData.Fail(2013, "Analysis result is empty"));
                }
                foreach (var keyValue in analysisResult.analysis_result)
                {
                    if (keyValue.key == "invoicedate")
                    {
                        keyValue.key = "invoice_date";
                    }
                    if (keyValue.key == "invoiceid")
                    {
                        keyValue.key = "invoice_id";
                    }
                    if (keyValue.key == "invoicetotal")
                    {
                        keyValue.key = "amount";
                    }
                }
                List<KeyValueFormatted> formattedResult = new List<KeyValueFormatted>();
                if (!string.IsNullOrEmpty(analysisResult.model_id))
                {
                    formattedResult = await _dataFormatting.DoDataFormatting(analysisResult.model_id, analysisResult.analysis_result);
                }
                analysisResultReturn = analysisResult;
                //將formattedResult中的newKey和newValue轉化爲key和value
                List<KeyValue> analysisResultFormatted = new List<KeyValue>();
                foreach (var item in formattedResult)
                {
                    KeyValue keyValue = new KeyValue();
                    keyValue.key = item.newKey ?? item.key;
                    keyValue.value = item.newValue ?? item.value;
                    keyValue.confidence = item.confidence;
                    keyValue.keyType = item.keyType;
                    analysisResultFormatted.Add(keyValue);
                }
                analysisResultReturn.analysis_result = analysisResultFormatted;

                List<KeyValueFormatted> analysisResultItemsFormatted = new List<KeyValueFormatted>();

                analysisResultItemsFormatted = await _dataFormatting.DoDataFormatting(
                    analysisResult.model_id,
                    (analysisResultItems ?? new List<AnalysisResultItem>()).SelectMany(x => x.key_value ?? new List<KeyValue>()).ToList()
                );
                List<AnalysisResultItem> analysisResultItemsFormattedReturn = new List<AnalysisResultItem>();
                foreach (var item in analysisResultItemsFormatted)
                {
                    AnalysisResultItem analysisResultItem = new AnalysisResultItem();
                    analysisResultItem.model_id = analysisResult.model_id;
                    analysisResultItem.content_name = item.key;
                    analysisResultItem.file_id = analysisResult.file_id;
                    analysisResultItem.key_value = new List<KeyValue>();
                    KeyValue keyValue = new KeyValue();
                    keyValue.key = item.newKey ?? item.key;
                    keyValue.value = item.newValue ?? item.value;
                    keyValue.confidence = item.confidence;
                    keyValue.keyType = item.keyType;
                    analysisResultItem.key_value.Add(keyValue);
                    analysisResultItemsFormattedReturn.Add(analysisResultItem);
                }
                analysisResultItemsReturn = analysisResultItemsFormattedReturn;

                requestRecord.step = "all completed";
                //return new JsonResult(ResultData.Success(analysisResult, analysisResultItems, "success"));
                return_script = System.Text.Json.JsonSerializer.Serialize(
                    ResultData.Success(analysisResultReturn, analysisResultItemsReturn, "success"),
                    new System.Text.Json.JsonSerializerOptions
                    {
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        WriteIndented = false
                    }
                );
                requestRecord.return_script = return_script;
                return new JsonResult(ResultData.Success(analysisResultReturn, analysisResultItemsReturn, "success"));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "AnalysisFile error");
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
            finally
            {
                // Save the request record regardless of success or failure
                requestRecord.save_time = DateTime.Now;
                await _dbHandle.SaveRequestRecord(requestRecord);
            }
        }

        /**
                    * Analyze the content of the uploaded file using Azure Document Intelligence and return the extracted information.
                    * @param invoiceRequestInfo The request information containing clientId and other details.
                    * @param file The uploaded file to be analyzed.
                    * @param userId The ID of the user making the request.
                    * @return An IActionResult containing the extracted invoice content or an error message.
                    not in use
                    */
        public async Task<IActionResult> GetFileAnalysisContent(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(invoiceRequestInfo.clientId) || !_clientIDVerfify.VerifyClientIdAsync(invoiceRequestInfo.clientId).Result)
                {
                    return new JsonResult(ResultData.Fail(2007, "client id error"));
                }

                InvoiceContent invoiceContent = new InvoiceContent();
                InvoiceContentConfidence invoiceContentConfidence = new InvoiceContentConfidence();
                List<InvoiceContentItems> invoiceContentItemsList = new List<InvoiceContentItems>();
                List<InvoiceContentItemsConfidence> invoiceContentItemsConfidenceList = new List<InvoiceContentItemsConfidence>();
                invoiceContent.request_time = DateTime.Now;
                Stream stream = file.OpenReadStream();
                invoiceContent.ocr_start_time = DateTime.Now;
                AzureKeyCredential credential = new AzureKeyCredential(_configuration["Azure:Key"]);
                DocumentIntelligenceClient client = new DocumentIntelligenceClient(
                    new Uri(_configuration["Azure:Endpoint"]), credential);

                BinaryData fileBinary = await BinaryData.FromStreamAsync(stream);
                AnalyzeDocumentOptions options = new AnalyzeDocumentOptions(
                    _configuration["Azure:ModelId"],
                    fileBinary
                );
                Operation<AnalyzeResult> operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed,
                    options);
                AnalyzeResult result = operation.Value;
                invoiceContent.ocr_completed_time = DateTime.Now;
                string formattedTime = DateTime.Now.ToString("yyyyMMddHHmmssfff");

                for (int i = 0; i < result.Documents.Count; i++)
                {
                    AnalyzedDocument document = result.Documents[i];
                    invoiceContent.file_id = formattedTime + "_" + file.FileName;
                    invoiceContent.client_id = invoiceRequestInfo.clientId;
                    invoiceContent.file_name = file.FileName;
                    invoiceContent.file_type = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
                    invoiceContent.confidence = result.Documents[i].Confidence;
                    invoiceContentConfidence.file_id = formattedTime + "_" + file.FileName;
                    invoiceContentConfidence.file_name = file.FileName;
                    invoiceContentConfidence.file_type = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
                    invoiceContentConfidence.overall_confidence = result.Documents[i].Confidence;
                    invoiceContent.model_id = _configuration["Azure:ModelId"];
                    invoiceContent.model_type = document.DocumentType;
                    if (document.Fields.TryGetValue("invoice_title", out DocumentField invoice_title_field))
                    {
                        if (invoice_title_field.Content != null && invoice_title_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.invoice_title = invoice_title_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.invoice_title = "";
                        }
                        invoiceContentConfidence.invoice_title = invoice_title_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.invoice_title = DefaultNullValue;
                        invoiceContentConfidence.invoice_title = 0.0f;
                    }
                    if (document.Fields.TryGetValue("machine_no", out DocumentField machine_no_field))
                    {
                        if (machine_no_field.Content != null && machine_no_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.machine_no = machine_no_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.machine_no = "";
                        }
                        invoiceContentConfidence.machine_no = machine_no_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.machine_no = DefaultNullValue;
                        invoiceContentConfidence.machine_no = 0.0f;
                    }
                    if (document.Fields.TryGetValue("invoice_code", out DocumentField invoice_code_field))
                    {
                        if (invoice_code_field.Content != null && invoice_code_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.invoice_code = invoice_code_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.invoice_code = "";
                        }
                        invoiceContentConfidence.invoice_code = invoice_code_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.invoice_code = DefaultNullValue;
                        invoiceContentConfidence.invoice_code = 0.0f;
                    }
                    if (document.Fields.TryGetValue("invoice_id", out DocumentField invoice_id_field))
                    {
                        if (invoice_id_field.Content != null && invoice_id_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.invoice_id = invoice_id_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.invoice_id = "";
                        }
                        invoiceContentConfidence.invoice_id = invoice_id_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.invoice_id = DefaultNullValue;
                        invoiceContentConfidence.invoice_id = 0.0f;
                    }
                    if (document.Fields.TryGetValue("invoice_date", out DocumentField invoice_date_field))
                    {
                        if (invoice_date_field.Content != null && invoice_date_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.invoice_date = invoice_date_field.Content.Replace(":", "").Replace("：", "");
                            if (invoiceContent.invoice_date.Contains("年") && invoiceContent.invoice_date.Contains("月") && invoiceContent.invoice_date.Contains("日"))
                            {
                                invoiceContent.invoice_date = DateTime.ParseExact(invoiceContent.invoice_date, "yyyy年MM月dd日", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                            }
                        }
                        else
                        {
                            invoiceContent.invoice_date = "";
                        }
                        invoiceContentConfidence.invoice_date = invoice_date_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.invoice_date = DefaultNullValue;
                        invoiceContentConfidence.invoice_date = 0.0f;
                    }
                    if (document.Fields.TryGetValue("verification_code", out DocumentField verification_code_field))
                    {
                        if (verification_code_field.Content != null && verification_code_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.verification_code = verification_code_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.verification_code = "";
                        }
                        invoiceContentConfidence.verification_code = verification_code_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.verification_code = DefaultNullValue;
                        invoiceContentConfidence.verification_code = 0.0f;
                    }
                    if (document.Fields.TryGetValue("buyer_name", out DocumentField buyer_name_field))
                    {
                        if (buyer_name_field.Content != null && buyer_name_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.buyer_name = buyer_name_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.buyer_name = "";
                        }
                        invoiceContentConfidence.buyer_name = buyer_name_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.buyer_name = DefaultNullValue;
                        invoiceContentConfidence.buyer_name = 0.0f;
                    }
                    if (document.Fields.TryGetValue("buyer_tax_id", out DocumentField buyer_tax_id_field))
                    {
                        if (buyer_tax_id_field.Content != null && buyer_tax_id_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.buyer_tax_id = buyer_tax_id_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.buyer_tax_id = "";
                        }
                        invoiceContentConfidence.buyer_tax_id = buyer_tax_id_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.buyer_tax_id = DefaultNullValue;
                        invoiceContentConfidence.buyer_tax_id = 0.0f;
                    }
                    if (document.Fields.TryGetValue("buyer_address", out DocumentField buyer_address_field))
                    {
                        if (buyer_address_field.Content != null && buyer_address_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.buyer_address = buyer_address_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.buyer_address = "";
                        }
                        invoiceContentConfidence.buyer_address = buyer_address_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.buyer_address = DefaultNullValue;
                        invoiceContentConfidence.buyer_address = 0.0f;
                    }
                    if (document.Fields.TryGetValue("buyer_bank_and_account", out DocumentField buyer_bank_and_account_field))
                    {
                        if (buyer_bank_and_account_field.Content != null && buyer_bank_and_account_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.buyer_bank_and_account = buyer_bank_and_account_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.buyer_bank_and_account = "";
                        }
                        invoiceContentConfidence.buyer_bank_and_account = buyer_bank_and_account_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.buyer_bank_and_account = DefaultNullValue;
                        invoiceContentConfidence.buyer_bank_and_account = 0.0f;
                    }
                    if (document.Fields.TryGetValue("password_area", out DocumentField password_area_field))
                    {
                        if (password_area_field.Content != null && password_area_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.password_area = password_area_field.Content;
                        }
                        else
                        {
                            invoiceContent.password_area = "";
                        }
                        invoiceContentConfidence.password_area = password_area_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.password_area = DefaultNullValue;
                        invoiceContentConfidence.password_area = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_name", out DocumentField seller_name_field))
                    {
                        if (seller_name_field.Content != null && seller_name_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_name = seller_name_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_name = "";
                        }
                        invoiceContentConfidence.seller_name = seller_name_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_name = DefaultNullValue;
                        invoiceContentConfidence.seller_name = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_tax_id", out DocumentField seller_tax_id_field))
                    {
                        if (seller_tax_id_field.Content != null && seller_tax_id_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_tax_id = seller_tax_id_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_tax_id = "";
                        }
                        invoiceContentConfidence.seller_tax_id = seller_tax_id_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_tax_id = DefaultNullValue;
                        invoiceContentConfidence.seller_tax_id = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_address", out DocumentField seller_address_field))
                    {
                        if (seller_address_field.Content != null && seller_address_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_address = seller_address_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_address = "";
                        }
                        invoiceContentConfidence.seller_address = seller_address_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_address = DefaultNullValue;
                        invoiceContentConfidence.seller_address = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_bank_and_account", out DocumentField seller_bank_and_account_field))
                    {
                        if (seller_bank_and_account_field.Content != null && seller_bank_and_account_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_bank_and_account = seller_bank_and_account_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_bank_and_account = "";
                        }
                        invoiceContentConfidence.seller_bank_and_account = seller_bank_and_account_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_bank_and_account = DefaultNullValue;
                        invoiceContentConfidence.seller_bank_and_account = 0.0f;
                    }
                    if (document.Fields.TryGetValue("items", out DocumentField items_field))
                    {
                        if (items_field.Content != null && items_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.items = items_field.Content;
                        }
                        else
                        {
                            invoiceContent.items = "";
                        }
                        invoiceContentConfidence.items = items_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.items = DefaultNullValue;
                        invoiceContentConfidence.items = 0.0f;
                    }
                    if (document.Fields.TryGetValue("sub_amount", out DocumentField sub_amount_field))
                    {
                        invoiceContent.sub_amount = sub_amount_field.ValueDouble.HasValue ? sub_amount_field.ValueDouble.Value.ToString() : "0.0";
                        invoiceContentConfidence.sub_amount = sub_amount_field.Confidence.HasValue ? (double)sub_amount_field.Confidence.Value : 0.0;
                    }
                    else
                    {
                        invoiceContent.sub_amount = DefaultNullValue;
                        invoiceContentConfidence.sub_amount = 0.0;
                    }
                    if (document.Fields.TryGetValue("tax_amount", out DocumentField tax_amount_field))
                    {
                        invoiceContent.tax_amount = tax_amount_field.ValueDouble.HasValue ? tax_amount_field.ValueDouble.Value.ToString() : "0.0";
                        invoiceContentConfidence.tax_amount = tax_amount_field.Confidence.HasValue ? (double)tax_amount_field.Confidence.Value : 0.0;
                    }
                    else
                    {
                        invoiceContent.tax_amount = DefaultNullValue;
                        invoiceContentConfidence.tax_amount = 0.0;
                    }
                    if (document.Fields.TryGetValue("amount", out DocumentField amount_field))
                    {
                        invoiceContent.amount = amount_field.ValueDouble.HasValue ? amount_field.ValueDouble.Value.ToString() : "0.0";
                        invoiceContentConfidence.amount = amount_field.Confidence.HasValue ? (double)amount_field.Confidence.Value : 0.0;
                    }
                    else
                    {
                        invoiceContent.amount = DefaultNullValue;
                        invoiceContentConfidence.amount = 0.0;
                    }
                    if (document.Fields.TryGetValue("amount_cn", out DocumentField amount_cn_field))
                    {
                        if (amount_cn_field.Content != null && amount_cn_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.amount_cn = amount_cn_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.amount_cn = "";
                        }
                        invoiceContentConfidence.amount_cn = amount_cn_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.amount_cn = DefaultNullValue;
                        invoiceContentConfidence.amount_cn = 0.0f;
                    }
                    if (document.Fields.TryGetValue("payee", out DocumentField payee_field))
                    {
                        if (payee_field.Content != null && payee_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.payee = payee_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.payee = "";
                        }
                        invoiceContentConfidence.payee = payee_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.payee = DefaultNullValue;
                        invoiceContentConfidence.payee = 0.0f;
                    }
                    if (document.Fields.TryGetValue("reviewer", out DocumentField reviewer_field))
                    {
                        if (reviewer_field.Content != null && reviewer_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.reviewer = reviewer_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.reviewer = "";
                        }
                        invoiceContentConfidence.reviewer = reviewer_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.reviewer = DefaultNullValue;
                        invoiceContentConfidence.reviewer = 0.0f;
                    }
                    if (document.Fields.TryGetValue("invoice_issuer", out DocumentField invoice_issuer_field))
                    {
                        if (invoice_issuer_field.Content != null && invoice_issuer_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.invoice_issuer = invoice_issuer_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.invoice_issuer = "";
                        }
                        invoiceContentConfidence.invoice_issuer = invoice_issuer_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.invoice_issuer = DefaultNullValue;
                        invoiceContentConfidence.invoice_issuer = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_seal", out DocumentField seller_seal_field))
                    {
                        if (seller_seal_field.Content != null && seller_seal_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_seal = seller_seal_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_seal = "";
                        }
                        invoiceContentConfidence.seller_seal = seller_seal_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_seal = DefaultNullValue;
                        invoiceContentConfidence.seller_seal = 0.0f;
                    }
                    if (document.Fields.TryGetValue("seller_tax_id_in_seal", out DocumentField seller_tax_id_in_seal_field))
                    {
                        if (seller_tax_id_in_seal_field.Content != null && seller_tax_id_in_seal_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.seller_tax_id_in_seal = seller_tax_id_in_seal_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.seller_tax_id_in_seal = "";
                        }
                        invoiceContentConfidence.seller_tax_id_in_seal = seller_tax_id_in_seal_field.Confidence;
                    }
                    else
                    {
                        invoiceContent.seller_tax_id_in_seal = DefaultNullValue;
                        invoiceContentConfidence.seller_tax_id_in_seal = 0.0f;
                    }
                    if (document.Fields.TryGetValue("remark", out DocumentField remark_field))
                    {
                        if (remark_field.Content != null && remark_field.Content.Trim().Length > 0)
                        {
                            invoiceContent.remark = remark_field.Content.Replace(":", "").Replace("：", "");
                        }
                        else
                        {
                            invoiceContent.remark = "";
                        }
                        invoiceContentConfidence.remark = remark_field.Confidence.GetValueOrDefault(0.0f);
                    }
                    else
                    {
                        invoiceContent.remark = DefaultNullValue;
                        invoiceContentConfidence.remark = 0.0f;
                    }
                    invoiceContent.file_result_id = (invoiceContent.invoice_id ?? "") + "_" + (invoiceContent.invoice_date ?? "") + "_" + (invoiceContent.buyer_tax_id ?? "");
                    invoiceContentConfidence.file_result_id = invoiceContent.file_result_id;

                    if (document.Fields.TryGetValue("detail_items", out DocumentField detail_item_field) && detail_item_field.FieldType == DocumentFieldType.List)
                    {
                        invoiceContentConfidence.items = detail_item_field.Confidence;
                        var detailItems = detail_item_field.ValueList;
                        for (int j = 0; j < detailItems.Count; j++)
                        {
                            DocumentField item = detailItems[j];
                            InvoiceContentItems invoiceContentItems = new InvoiceContentItems();
                            InvoiceContentItemsConfidence invoiceContentItemsConfidence = new InvoiceContentItemsConfidence();
                            invoiceContentItems.file_id = formattedTime + "_" + file.FileName;
                            invoiceContentItems.file_result_id = invoiceContent.file_result_id;
                            invoiceContentItems.item_no = (j + 1).ToString();
                            invoiceContentItemsConfidence.file_id = formattedTime + "_" + file.FileName;
                            invoiceContentItemsConfidence.file_result_id = invoiceContent.file_result_id;
                            invoiceContentItemsConfidence.item_no = (j + 1).ToString();
                            if (item.ValueDictionary.TryGetValue("item_name", out DocumentField item_name_field))
                            {
                                invoiceContentItems.item_name = item_name_field.Content;
                                invoiceContentItemsConfidence.item_name = item.ValueDictionary["item_name"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.item_name = DefaultNullValue;
                                invoiceContentItemsConfidence.item_name = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("item_unit", out DocumentField item_unit_field))
                            {
                                invoiceContentItems.item_unit = item_unit_field.ValueDouble ?? 0.0;
                                invoiceContentItemsConfidence.item_unit = item.ValueDictionary["item_unit"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.item_unit = 0.0;
                                invoiceContentItemsConfidence.item_unit = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("item_quantity", out DocumentField item_quantity_field))
                            {
                                invoiceContentItems.item_quantity = (int?)(item_quantity_field.ValueInt64 ?? 0);
                                invoiceContentItemsConfidence.item_quantity = item.ValueDictionary["item_quantity"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.item_quantity = 0;
                                invoiceContentItemsConfidence.item_quantity = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("unit_price", out DocumentField item_unit_price_field))
                            {
                                invoiceContentItems.unit_price = item_unit_price_field.ValueDouble ?? 0.0;
                                invoiceContentItemsConfidence.unit_price = item.ValueDictionary["unit_price"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.unit_price = 0.0;
                                invoiceContentItemsConfidence.unit_price = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("amount", out DocumentField item_amount_field))
                            {
                                invoiceContentItems.amount = item_amount_field.ValueDouble ?? 0.0;
                                invoiceContentItemsConfidence.amount = item.ValueDictionary["amount"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.amount = 0.0;
                                invoiceContentItemsConfidence.amount = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("tax_rate", out DocumentField item_tax_rate_field))
                            {
                                invoiceContentItems.tax_rate = item_tax_rate_field.ValueDouble ?? 0.0;
                                invoiceContentItemsConfidence.tax_rate = item.ValueDictionary["tax_rate"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.tax_rate = 0.0;
                                invoiceContentItemsConfidence.tax_rate = 0.0f;
                            }
                            if (item.ValueDictionary.TryGetValue("tax_amount", out DocumentField item_tax_amount_field))
                            {
                                invoiceContentItems.tax_amount = item_tax_amount_field.ValueDouble ?? 0.0;
                                invoiceContentItemsConfidence.tax_amount = item.ValueDictionary["tax_amount"].Confidence ?? 0.0f;
                            }
                            else
                            {
                                invoiceContentItems.tax_amount = 0.0;
                                invoiceContentItemsConfidence.tax_amount = 0.0f;
                            }
                            invoiceContentItemsList.Add(invoiceContentItems);
                            invoiceContentItemsConfidenceList.Add(invoiceContentItemsConfidence);
                        }
                    }
                }
                invoiceContent.file_save_path = "https://" + _configuration["Minio:Endpoint"] + "/" + _configuration["Minio:BucketName"] + "/" +
                 invoiceContent.model_id + "/" + file.FileName;
                invoiceContent.minio_start_time = DateTime.Now;
                await _minioService.UploadFileAsync(invoiceContent.model_id + "/" + file.FileName, file);
                invoiceContent.minio_completed_time = DateTime.Now;

                await _dbHandle.SaveInvoiceContent(invoiceContent);
                await _dbHandle.SaveInvoiceContentConfidence(invoiceContentConfidence);
                await _dbHandle.SaveInvoiceContentItems(invoiceContentItemsList);
                await _dbHandle.SaveInvoiceContentItemsConfidence(invoiceContentItemsConfidenceList);

                return new JsonResult(ResultData.Success(invoiceContent, invoiceContentConfidence, invoiceContentItemsList, invoiceContentItemsConfidenceList, "success"));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetFileAnalysisContent error");
                return new JsonResult(ResultData.Fail(2008, e.Message));
            }
        }

        /**
                    * Retrieve all model fields stored in the database.
                    * @return An IActionResult containing the list of all model fields or an error message.
                    */
        public async Task<IActionResult> GetAllModelFields()
        {
            try
            {
                var modelFields = await _dbHandle.GetAllModelFieldsAsync();
                return new JsonResult(ResultData.Success(modelFields, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all model fields.");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }
    }
}
