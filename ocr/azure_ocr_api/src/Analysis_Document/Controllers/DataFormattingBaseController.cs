using Analysis_Document.Models.DataFormat;
using Analysis_Document.Services;
using Analysis_Document.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/**
    * DataFormattingBaseController class provides API endpoints to manage data formatting rules.
    * It allows clients to retrieve, save, update, and delete data formatting rules.
    * The controller interacts with the IDataFormatService for business logic and database operations.
    */
namespace Analysis_Document.Controllers
{
    [Route("api/data-formatting")]
    public class DataFormattingBaseController : ControllerBase
    {
        private readonly ILogger<DataFormattingBaseController> _logger;
        private readonly IDataFormatService dataFormatService;

        public DataFormattingBaseController(ILogger<DataFormattingBaseController> logger, IDataFormatService dataFormatService)
        {
            this.dataFormatService = dataFormatService;
            _logger = logger;
        }

/**
            * Retrieve a list of data formatting rules based on the provided DataFormattingBase criteria.
            * @param dataFormattingBase The criteria for fetching data formatting rules.
            * @return An IActionResult containing the list of data formatting rules or an error message.
            */
        [HttpGet("get-data-format-list")]
        [Authorize]
        public async Task<IActionResult> GetDataFormatList([FromQuery] DataFormattingBase dataFormattingBase)
        {

            var result = await dataFormatService.GetDataFormatList(dataFormattingBase);
            return result;
        }

/**
            * Save a new data formatting rule to the database.
            * @param dataFormattingBase The data formatting rule to be saved.
            * @return An IActionResult indicating success or failure of the operation.
            */
        [HttpPost("save-data-format")]
        [Authorize]
        public async Task<IActionResult> SaveDataFormat([FromBody] DataFormattingBase dataFormattingBase)
        {
            /*  if (!ModelState.IsValid)
              {
                  return BadRequest(ModelState);
              }*/
            var result = await dataFormatService.SaveDataFormat(dataFormattingBase);
            return result;
        }

/**
            * Update an existing data formatting rule in the database.
            * @param dataFormattingBase The data formatting rule with updated information.
            * @return An IActionResult indicating success or failure of the operation.
            */
        [HttpPut("update-data-format")]
        [Authorize]
        public async Task<IActionResult> UpdateDataFormat([FromBody] DataFormattingBase dataFormattingBase)
        {
            /* if (!ModelState.IsValid)
             {
                 return BadRequest(ModelState);
             }*/
            var result = await dataFormatService.UpdateDataFormat(dataFormattingBase);
            return result;
        }

/**
            * Delete a data formatting rule from the database based on its ID.
            * @param id The ID of the data formatting rule to be deleted.
            * @param user The user performing the deletion.
            * @return An IActionResult indicating success or failure of the operation.
            */
        [HttpDelete("delete-data-format")]
        [Authorize]
        public async Task<IActionResult> DeleteDataFormat([FromQuery] long id, [FromQuery] string user)
        {

            var result = await dataFormatService.DeleteDataFormat(id, user);
            return result;
        }

        /**
            * Retrieve a list of all available formatting rules from the database.
            * @return An IActionResult containing the list of all formatting rules or an error message.
            */
        [HttpGet("get-rule-list")]
        [Authorize]
        public async Task<IActionResult> GetRuleList()
        {

            try
            {
                var result = await dataFormatService.GetRuleList();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving rule list.");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }


    }
}