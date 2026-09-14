using System.Security.Claims;
using Analysis_Document.Models;
using azure_ocr_api.src.Analysis_Document.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/**
    * DIAnalysisController class provides API endpoints for document analysis operations.
    * It allows clients to analyze files, check model IDs, and retrieve model information.
    * The controller interacts with the IDIAnalysisService for business logic and database operations.
    */
namespace Analysis_Document.Controllers
{
    //[ApiController]
    [Route("diapi/")]
    public class DIAnalysisController : ControllerBase
    {
        private readonly IDIAnalysisService _dIAnalysisService;

        private readonly ILogger<DIAnalysisController> _logger;

        public DIAnalysisController(IDIAnalysisService dIAnalysisService, ILogger<DIAnalysisController> logger)
        {
            _dIAnalysisService = dIAnalysisService;
            _logger = logger;
        }

        /**
         * Analyze the content of a file based on the provided InvoiceRequestInfo and user information.
         * @param invoiceRequestInfo The request containing invoice details.
         * @param file The file to be analyzed.
         * @return An IActionResult containing the analysis result or an error message.
           not inuse
         */
        [HttpPost("analysisfilevalid")]
        [Authorize]
        public async Task<IActionResult> GetFileAnalysisContents([FromBody] InvoiceRequestInfo invoiceRequestInfo, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            var result = await _dIAnalysisService.GetFileAnalysisContent(invoiceRequestInfo, file, userClaim.Value);
            return result;
        }

        /**
                    * Check if a model ID exists for the given ModelInfo and user.
                    * @param modelInfo The model information containing the model ID to be checked.
                    * @return An IActionResult indicating whether the model ID exists or not.
                    */
        [HttpPost("checkModelid")]
        [Authorize]
        public async Task<IActionResult> CheckModelIdExists([FromBody] ModelInfo modelInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            var result = await _dIAnalysisService.CheckModelIdExists(modelInfo, userClaim.Value);
            return result;
        }
        /**
                    * Initialize a new model ID based on the provided ModelInfo and user.
                    * @param modelInfo The model information containing details for initializing the model ID.
                    * @return An IActionResult indicating the result of the initialization operation.
                    */
        /// <summary>
        /// use this API to init model id in OCR Web if not exists.
        /// </summary>            
        [HttpPost("init-modelid")]
        [Authorize]
        public async Task<IActionResult> InitModelId([FromBody] ModelInfo modelInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            var result = await _dIAnalysisService.CheckModelIdExists(modelInfo, userClaim.Value);
            return result;
        }
        /**
            * Analyze a file based on the provided InvoiceRequestInfo and user information.
            * @param invoiceRequestInfo The request containing invoice details.
            * @param file The file to be analyzed.
            * @return An IActionResult containing the analysis result or an error message.
            */
        /// <summary>
        /// Analyze a file based on the provided InvoiceRequestInfo and file.
        /// If model id has changed, need to re-init the model in OCR Web.
        /// </summary>
        [HttpPost("analysisFile")]
        [Authorize]
        public async Task<IActionResult> AnalysisFile([FromForm] InvoiceRequestInfo invoiceRequestInfo, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            _logger.LogInformation("AnalysisFile called with invoiceRequestInfo: {@InvoiceRequestInfo}", invoiceRequestInfo);
            _logger.LogInformation("File name: {FileName}, region: {invoiceRegion}, type: {invoiceType}, clientId: {clientId}, user: {User}",
            file?.FileName,
            invoiceRequestInfo?.invoiceRegion,
            invoiceRequestInfo?.invoiceType,
            invoiceRequestInfo?.clientId,
            userClaim.Value
            );
            var result = await _dIAnalysisService.AnalysisFile(invoiceRequestInfo, file, userClaim.Value);
            return result;
        }

        /**
            * Directly analyze a file based on the provided InvoiceRequestInfo and user information.
            * Dont need init and store analysis results to DB.
            * @param invoiceRequestInfo The request containing invoice details.
            * @param file The file to be analyzed.
            * @return An IActionResult containing the analysis result or an error message.
            */
        /// <summary>
        /// Analyze a file based on the provided InvoiceRequestInfo and file.
        /// If your model id has re-trained but not change the model id, you can use this API to directly analyze without init again.
        /// </summary>
        [HttpPost("analysisFileDirect")]
        [Authorize]
        public async Task<IActionResult> AnalysisFileDirect([FromForm] InvoiceRequestInfo invoiceRequestInfo, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            _logger.LogInformation("AnalysisFile called with invoiceRequestInfo: {@InvoiceRequestInfo}", invoiceRequestInfo);
            _logger.LogInformation("File name: {FileName}, region: {invoiceRegion}, type: {invoiceType}, clientId: {clientId}, user: {User}",
            file?.FileName,
            invoiceRequestInfo?.invoiceRegion,
            invoiceRequestInfo?.invoiceType,
            invoiceRequestInfo?.clientId,
            userClaim.Value
            );
            var result = await _dIAnalysisService.AnalysisFileDirect(invoiceRequestInfo, file, userClaim.Value);
            return result;
        }
        /**
            * Retrieve model information based on the provided ModelInfo criteria.
            * @param modelInfo The model information criteria for fetching model details.
            * @return An IActionResult containing the model information or an error message.
            */
        [HttpGet("GetModelInfo")]
        [Authorize]
        public async Task<IActionResult> GetModelInfo(ModelInfo modelInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _dIAnalysisService.GetModelInfo(modelInfo);
            return result;
        }

        /**
                    * Retrieve a list of composed model IDs from the database.
                    * @return An IActionResult containing the list of composed model IDs or an error message.
                    */
        [HttpGet("GetComposeModelID")]
        [Authorize]
        public async Task<IActionResult> GetComposeModelID()
        {
            var result = await _dIAnalysisService.GetComposeModelID();
            return result;
        }

        /**
                    * Retrieve model information based on the provided composed model ID.
                    * @param composeModelId The composed model ID for fetching model details.
                    * @return An IActionResult containing the model information or an error message.
                    */
        [HttpGet("GetModelID")]
        [Authorize]
        public async Task<IActionResult> GetModelID(string composeModelId)
        {
            var result = await _dIAnalysisService.GetModelID(composeModelId);
            return result;
        }

        /**
                    * Retrieve table column information based on the provided table name.
                    * @param table_name The name of the table for fetching column details.
                    * @return An IActionResult containing the table column information or an error message.
                    */
        [HttpGet("GetTableColumn")]
        [Authorize]
        public async Task<IActionResult> GetTableColumn(string table_name)
        {
            var result = await _dIAnalysisService.GetTableColumn(table_name);
            return result;
        }

        /**
                    * Retrieve table data based on the provided table name and time range.
                    * @param table_name The name of the table for fetching data.
                    * @param start_time The start time of the time range.
                    * @param end_time The end time of the time range.
                    * @return An IActionResult containing the table data or an error message.
                    */
        [HttpGet("GetTableData")]
        [Authorize]
        public async Task<IActionResult> GetTableData(string table_name, string start_time, string end_time)
        {
            DateTime startTime = Convert.ToDateTime(start_time);
            DateTime endTime = Convert.ToDateTime(end_time);
            var result = await _dIAnalysisService.GetTableData(table_name, startTime, endTime);
            return result;
        }

        /**
            * Retrieve a list of all available formatting rules from the database.
            * @return An IActionResult containing the list of all formatting rules or an error message.
            */
        [HttpGet("GetAllModelFields")]
        [Authorize]
        public async Task<IActionResult> GetAllModelFields()
        {
            var result = await _dIAnalysisService.GetAllModelFields();
            return result;
        }
    }
}