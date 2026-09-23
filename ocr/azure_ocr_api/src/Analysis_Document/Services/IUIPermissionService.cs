using Analysis_Document.Models;
using Analysis_Document.Models.UIPermission;
using Microsoft.AspNetCore.Mvc;

namespace Analysis_Document.Services
{
    public interface IUIPermissionService
    {
        Task<IActionResult> findByEmplId(string emplId);
        Task<IActionResult> findByPermissionsType(string permissionsType);
        Task<IActionResult> savePermissionsType(PermissionsType permissionsType);
        Task<IActionResult> deletePermissionsType(long id);
        Task<IActionResult> findInternalPermissions(InternalPermissions internalPermission);
        Task<IActionResult> QueryAuthority(string emplId);
        Task<IActionResult> findInternalPermissionsByEmplId(string emplId);
        Task<IActionResult> saveInternalPermissions(InternalPermissions internalPermissions);
        Task<IActionResult> deleteInternalPermissions(long id);
        Task<IActionResult> findPagePermissions(string pageId,string PermissionsType);
        Task<IActionResult> savePagePermissions(PagePermissions pagePermissions);
        Task<IActionResult> updatePagePermissions(PagePermissions pagePermissions);
        Task<IActionResult> deletePagePermissions(long id);
        Task<IActionResult> findPageIds();
        Task<IActionResult> findPageInfos();
    

    }
}