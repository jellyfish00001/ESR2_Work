namespace Analysis_Document.Services.Impl
{
    using Analysis_Document.Models.DataFormat;
    using Analysis_Document.Respositories;
    using Analysis_Document.Services;
    using Analysis_Document.Utilities;
    using Microsoft.AspNetCore.Mvc;
    using System.Data;
    using System.Threading.Tasks;

    public class DataFormatService : IDataFormatService
    {
        private readonly ILogger<DataFormatService> _logger;
        private readonly DataFormatDbHandle _dataFormatDbHandle;
        public DataFormatService(ILogger<DataFormatService> logger, DataFormatDbHandle dataFormatDbHandle)
        {
            _logger = logger;
            _dataFormatDbHandle = dataFormatDbHandle;
        }
        /**
            * Retrieve a list of data formatting rules based on the provided DataFormattingBase criteria.
            * @param dataFormattingBase The criteria for fetching data formatting rules.
            * @return An IActionResult containing the list of data formatting rules or an error message.
            */
        public async Task<IActionResult> GetDataFormatList(DataFormattingBase dataFormattingBase)
        {
            try
            {
                List<DataFormattingBase> dataFormats = await _dataFormatDbHandle.GetDataFormattingBase(dataFormattingBase);
                return new JsonResult(ResultData.Success(dataFormats, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving data format list.");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

/**
            * Save a new data formatting rule to the database.
            * @param dataFormattingBase The data formatting rule to be saved.
            * @return An IActionResult indicating success or failure of the operation.
            */
        public async Task<IActionResult> SaveDataFormat(DataFormattingBase dataFormattingBase)
        {
            try
            {
                await _dataFormatDbHandle.AddDataFormattingBase(dataFormattingBase);
                return new JsonResult(ResultData.Success("OK", "Data format saved successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving data format.");
                return new JsonResult(ResultData.Fail(2013, ex.Message));
            }
        }

/**
            * Update an existing data formatting rule in the database.
            * @param dataFormattingBase The data formatting rule with updated information.
            * @return An IActionResult indicating success or failure of the operation.
            */
        public async Task<IActionResult> UpdateDataFormat(DataFormattingBase dataFormattingBase)
        {
            try
            {
                await _dataFormatDbHandle.SaveDataFormattingBaseLog(
                    dataFormattingBase.id ?? 0,
                    "U",
                    dataFormattingBase.create_user ?? string.Empty
                );
                await _dataFormatDbHandle.UpdateDataFormattingBase(dataFormattingBase);
                return new JsonResult(ResultData.Success("OK", "Data format update successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating data format.");
                return new JsonResult(ResultData.Fail(2013, ex.Message));
            }
        }

/**
            * Delete a data formatting rule from the database based on its ID.
            * @param id The ID of the data formatting rule to be deleted.
            * @param user The user performing the deletion.
            * @return An IActionResult indicating success or failure of the operation.
            */
        public async Task<IActionResult> DeleteDataFormat(long id, string user)
        {
            try
            {
                await _dataFormatDbHandle.SaveDataFormattingBaseLog(id, "D", user);
                await _dataFormatDbHandle.DeleteDataFormattingBase(id);
                return new JsonResult(ResultData.Success("OK", "Data format deleted successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting data format.");
                return new JsonResult(ResultData.Fail(2013, ex.Message));
            }
        }

/**
            * Retrieve a list of all available formatting rules from the database.
            * @return An IActionResult containing the list of all formatting rules or an error message.
            */
        public async Task<IActionResult> GetRuleList()
        {
            try
            {
                List<RuleBase> rules = await _dataFormatDbHandle.GetRuleBase();
                return new JsonResult(ResultData.Success(rules, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving rule list.");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }
    }
}