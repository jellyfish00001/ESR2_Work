using Analysis_Document.Models;
using Analysis_Document.Utilities;
using azure_ocr_api.src.Analysis_Document.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/**
    * ClientController class provides API endpoints to manage client IDs.
    * It allows clients to generate new client IDs and query existing client ID information.
    * The controller interacts with the IClientService for business logic and database operations.
    */
namespace Analysis_Document.Controllers
{

    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly ILogger<ClientController> _logger;

        public ClientController(IClientService clientService, ILogger<ClientController> logger)
        {
            _clientService = clientService;
            _logger = logger;
        }

        /**
                    * Generate a new client ID based on the provided RequestClientId information.
                    * If a client ID already exists for the given ea_id and system_name, return the existing one.
                    * @param requestClientId The request containing ea_id, system_name, and system_desc.
                    * @return An IActionResult containing the generated or existing client ID or an error message.
                    */
        [HttpPost]
        [Route("GenClientId")]
        [Authorize]
        public async Task<IActionResult> GenClientIdAsync([FromBody] RequestClientId requestClientId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var clientId = await _clientService.GenClientIdAsync(requestClientId);
                return clientId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetClientIdAsync");
                return StatusCode(500, "Internal server error");
            }
        }

        /**
                    * Query client ID information based on the provided RequestClientId criteria.
                    * @param requestClientId The request containing ea_id and system_name to query client ID information.
                    * @return An IActionResult containing the client ID information or an error message.
                    */
        [HttpGet]
        [Route("QueryClientIdInfo")]
        [Authorize]
        public async Task<IActionResult> QueryClientIdInfo(RequestClientId requestClientId)
        {

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var clientId = await _clientService.GetClientIdAsync(requestClientId);

                return clientId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetClientIdAsync");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}