namespace azure_ocr_api.src.Analysis_Document.Services.Impl
{
    using System;
    using System.Threading.Tasks;
    using azure_ocr_api.src.Analysis_Document.DTOs;
    using global::Analysis_Document.Models;
    using global::Analysis_Document.Utilities;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class ClientService : IClientService
    {
         private readonly AppDbContext _context;
         private readonly ILogger<ClientService> _logger;
         
         public ClientService(AppDbContext context, ILogger<ClientService> logger)
         {
            _context = context;
            _logger = logger;
         }
         
         /**
            * Generate a new client ID based on the provided RequestClientId information.
            * If a client ID already exists for the given ea_id and system_name, return the existing one.
            * @param requestClientId The request containing ea_id, system_name, and system_desc.
            * @return An IActionResult containing the generated or existing client ID or an error message.
            */
        public async Task<IActionResult> GenClientIdAsync(RequestClientId requestClientId)
        {
            try
            {
                RequestClientId _requestClientId = requestClientId;

                if (string.IsNullOrEmpty(_requestClientId.ea_id))
                {
                    return new JsonResult(ResultData.Fail(2003, "ea_id is null"));
                }
                if (string.IsNullOrEmpty(_requestClientId.system_name))
                {
                    return new JsonResult(ResultData.Fail(2003, "system_name is null"));
                }
                var sql = @"SELECT generate_client_id client_id, eaid ea_id, system_name, system_desc FROM client_info WHERE eaid = {0} AND system_name = {1}";
                List<ResponseClientId> result = await _context.MyFromSqlRawAsync<ResponseClientId>(sql, _requestClientId.ea_id, _requestClientId.system_name);
                if (result.Count > 0)
                {
                    return new JsonResult(ResultData.Success(result, "ClientID already exists"));
                }

                string formattedTime = DateTime.Now.ToString("yyyyMMddHHmmssfff");

                string requestClientIdEAId = formattedTime + "_" + _requestClientId.ea_id;
                sql = @"INSERT INTO client_info 
                        (generate_client_id, eaid, system_name, system_desc, generatetime) 
                        VALUES ({0}, {1},{2}, {3},now() )";


                await _context.MyExecuteSqlRawAsync(sql,
                    requestClientIdEAId,
                    _requestClientId.ea_id,
                    _requestClientId.system_name,
                    _requestClientId.system_desc ?? string.Empty);

                return new JsonResult(ResultData.Success(result, "ClientID generated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return new JsonResult(ResultData.Fail(2002, ex.Message));
            }
        }

/**
            * Retrieve the client ID based on the provided RequestClientId information.
            * @param requestClientId The request containing ea_id and/or system_name.
            * @return An IActionResult containing the list of matching client IDs or an error message.
            */
        public async Task<IActionResult> GetClientIdAsync(RequestClientId requestClientId)
        {
            try
            {

                var sql = "";
                List<ResponseClientId> result = new List<ResponseClientId>();
                if (requestClientId.ea_id != null && requestClientId.system_name != null)
                {
                    sql = @"SELECT generate_client_id client_id, eaid ea_id, system_name, system_desc 
                    FROM client_info WHERE eaid LIKE '%' || {0} || '%' AND system_name LIKE '%' || {1} || '%'";
                    result = await _context.MyFromSqlRawAsync<ResponseClientId>(
                        sql, requestClientId.ea_id, requestClientId.system_name);
                }
                else if (requestClientId.ea_id != null)
                {
                    sql = @"SELECT generate_client_id client_id, eaid ea_id, system_name, system_desc 
                    FROM client_info WHERE eaid LIKE '%' || {0} || '%'";
                    result = await _context.MyFromSqlRawAsync<ResponseClientId>(
                        sql, requestClientId.ea_id);
                }
                else if (requestClientId.system_name != null)
                {
                    sql = @"SELECT generate_client_id client_id, eaid ea_id, system_name, system_desc 
                    FROM client_info WHERE system_name LIKE '%' || {0} || '%'";
                    result = await _context.MyFromSqlRawAsync<ResponseClientId>(
                        sql, requestClientId.system_name);
                }
                if (result.Count > 0)
                {
                    return new JsonResult(ResultData.Success(result, "Data found"));
                }
                else
                {
                    return new JsonResult(ResultData.Fail(2001, "No data found"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return new JsonResult(ResultData.Fail(2002, ex.Message));
            }
        }

    
    }
}
