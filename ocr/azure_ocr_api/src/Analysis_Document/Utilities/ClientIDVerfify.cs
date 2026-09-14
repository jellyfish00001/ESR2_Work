using Analysis_Document.Models;
using azure_ocr_api.src.Analysis_Document.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Analysis_Document.Utilities
{
    public class ClientIDVerfify
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ClientIDVerfify> _logger;
        public ClientIDVerfify(AppDbContext context, ILogger<ClientIDVerfify> logger)
        {
            _context = context;
            _logger = logger;
        }
        /**
            * Verify if the provided client ID exists in the database.
            * @param clientId The client ID to be verified.
            * @return A boolean indicating whether the client ID exists (true) or not (false).
            */
        public async Task<bool> VerifyClientIdAsync(string clientId)
        {
            if (clientId.Length < 17)
            {
                return false;
            }
            try
            {
                var sql = @"SELECT generate_client_id client_id, eaid ea_id, system_name, system_desc  FROM client_info WHERE generate_client_id = {0}";
                List<ResponseClientId> result = await _context.MyFromSqlRawAsync<ResponseClientId>(sql, clientId);
                if (result.Count > 0)
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in VerifyClientIdAsync");
                return false;
            }
        }
    }
}