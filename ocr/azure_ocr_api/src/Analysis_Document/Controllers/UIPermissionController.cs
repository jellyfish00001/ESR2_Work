using Analysis_Document.Models;
using Analysis_Document.Models.UIPermission;
using Analysis_Document.Services;
using Analysis_Document.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

/**
 * UIPermissionController handles HTTP requests related to UI permissions management.
 * It provides endpoints for managing employee info, permission types, internal permissions, and page permissions.
 */
namespace Analysis_Document.Controllers
{
    [Route("api/ui-permissions")]
    public class UIPermissionController : ControllerBase
    {
        private readonly IUIPermissionService _uiPermissionService;
        private readonly ILogger<UIPermissionController> _logger;

        public UIPermissionController(IUIPermissionService uiPermissionService, ILogger<UIPermissionController> logger)
        {
            _uiPermissionService = uiPermissionService;
            _logger = logger;
        }

        /**
        * Find employee information by employee ID.
        * @param emplId The employee ID to search for.
        * @return An IActionResult containing the employee information or an error message.
        */
        [HttpGet("find-employee-info/{emplId}")]
        [Authorize]
        public async Task<IActionResult> findEmployeeInfo(string emplId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.findByEmplId(emplId);
            return result;
        }

        /**
        * Find permission types by permission type name.
        * @param permissionsType The permission type name to search for.
        * @return An IActionResult containing the permission types or an error message.
        */
        [HttpGet("find-permissions-type")]
        [Authorize]
        public async Task<IActionResult> findPermissionsType(string permissionsType)
        {
            /* if (!ModelState.IsValid)
             {
                 return BadRequest(ModelState);
             }*/
            //Console.WriteLine($"Finding permissions type: {permissionsType}");
            var result = await _uiPermissionService.findByPermissionsType(permissionsType);
            return result;
        }

/**
        * Save a new permission type.
        * @param permissionsType The PermissionsType object to save.
        * @return An IActionResult indicating the result of the save operation.
        */
        [HttpPost("save-permissions-type")]
        [Authorize]
        public async Task<IActionResult> savePermissionsType([FromBody] PermissionsType permissionsType)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.savePermissionsType(permissionsType);
            return result;
        }

        /**
        * Delete a permission type by ID.
        * @param id The ID of the permission type to delete.
        * @return An IActionResult indicating the result of the delete operation.
        */
        [HttpDelete("delete-permissions-type/{id}")]
        [Authorize]
        public async Task<IActionResult> deletePermissionsType(long id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.deletePermissionsType(id);
            return result;
        }

        /**
        * Find internal permissions by employee ID and permission type.
        * @param emplId The employee ID to search for.
        * @param permissionsType The permission type to filter by.
        * @return An IActionResult containing the internal permissions or an error message.
        */
        [HttpGet("find-internal-permissions")]
        [Authorize]
        public async Task<IActionResult> findInternalPermissions(String emplId, string permissionsType)
        {
            /*if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }*/
            var internalPermission = new InternalPermissions
            {
                empl_id = emplId,
                permissions_type = permissionsType
            };
            var result = await _uiPermissionService.findInternalPermissions(internalPermission);
            return result;
        }

/**
        * Query authority by employee ID.
        * @param emplId The employee ID to search for.
        * @return An IActionResult containing the authority information or an error message.
        */
        [HttpGet("query-authority")]
        [Authorize]
        public async Task<IActionResult> queryAuthority(string emplId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.QueryAuthority(emplId);
            return result;
        }

        /**
        * Query authority using HttpRequest to extract employee ID from query parameters.
        * @param request The HttpRequest containing the query parameters.
        * @return An IActionResult containing the authority information or an error message.
        */
        [HttpGet("authority")]
        [Authorize]
        public async Task<IActionResult> Authority(HttpRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var emplId = request.Query["emplId"].ToString();
                var result = await _uiPermissionService.QueryAuthority(emplId);
                return result;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /**
        * Find internal permissions by employee ID.
        * @param emplId The employee ID to search for.
        * @return An IActionResult containing the internal permissions or an error message.
        */  
        [HttpGet("find-internal-permissions-by-empl-id/{emplId}")]
        [Authorize]
        public async Task<IActionResult> findInternalPermissionsByEmplId(string emplId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.findInternalPermissionsByEmplId(emplId);
            return result;
        }

        /**
        * Save a new internal permission.
        * @param internalPermissions The InternalPermissions object to save.
        * @return An IActionResult indicating the result of the save operation.
        */
        [HttpPost("save-internal-permissions")]
        [Authorize]
        public async Task<IActionResult> saveInternalPermissions([FromBody] InternalPermissions internalPermissions)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.saveInternalPermissions(internalPermissions);
            return result;
        }

/**
        * Delete an internal permission by ID.
        * @param id The ID of the internal permission to delete.
        * @return An IActionResult indicating the result of the delete operation.
        */
        [HttpDelete("delete-internal-permissions/{id}")]
        [Authorize]
        public async Task<IActionResult> deleteInternalPermissions(long id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.deleteInternalPermissions(id);
            return result;
        }

/**
        * Find page permissions by page ID and permission type.
        * @param pageId The page ID to search for.
        * @param PermissionsType The permission type to filter by.
        * @return An IActionResult containing the page permissions or an error message.
        */
        [HttpGet("find-page-permissions")]
        [Authorize]
        public async Task<IActionResult> findPagePermissions(string pageId, string PermissionsType)
        {
            /*if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }*/
            var result = await _uiPermissionService.findPagePermissions(pageId, PermissionsType);
            return result;
        }

        /**
        * Save a new page permission.
        * @param pagePermissions The PagePermissions object to save.
        * @return An IActionResult indicating the result of the save operation.
        */
        [HttpPost("save-page-permissions")]
        [Authorize]
        public async Task<IActionResult> savePagePermissions([FromBody] PagePermissions pagePermissions)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // var emplId = UserNameRestore.GetUserName(User.Identity?.Name);
            var result = await _uiPermissionService.savePagePermissions(pagePermissions);
            return result;
        }

/**
        * Update an existing page permission.
        * @param pagePermissions The PagePermissions object with updated information.
        * @return An IActionResult indicating the result of the update operation.
        */
        [HttpPut("update-page-permissions")]
        [Authorize]
        public async Task<IActionResult> updatePagePermissions([FromBody] PagePermissions pagePermissions)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.updatePagePermissions(pagePermissions);
            return result;
        }

/**
        * Delete a page permission by ID.
        * @param id The ID of the page permission to delete.
        * @return An IActionResult indicating the result of the delete operation.
        */  
        [HttpDelete("delete-page-permissions/{id}")]
        [Authorize]
        public async Task<IActionResult> deletePagePermissions(long id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.deletePagePermissions(id);
            return result;
        }

        /**
        * Find all page IDs.
        * @return An IActionResult containing the list of page IDs or an error message.
        */
        [HttpGet("find-page-ids")]
        [Authorize]
        public async Task<IActionResult> findPageIds()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.findPageIds();
            return result;
        }

/**
        * Find all page information.
        * @return An IActionResult containing the list of page information or an error message.
        */
        [HttpGet("find-page-infos")]
        [Authorize]
        public async Task<IActionResult> findPageInfos()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _uiPermissionService.findPageInfos();
            return result;
        }
    }
}