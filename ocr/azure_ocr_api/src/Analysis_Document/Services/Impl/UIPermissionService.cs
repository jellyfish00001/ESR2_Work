using Analysis_Document.Models;
using Analysis_Document.Models.UIPermission;
using Analysis_Document.Respositories;
using Analysis_Document.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

/**
    * UIPermissionService class provides methods to manage UI permissions, including retrieving and modifying
    * employee information, permission types, internal permissions, page permissions, and page information.
    * It interacts with the UIPermissionDbHandle for database operations.
    */  
namespace Analysis_Document.Services.Impl
{
    public class UIPermissionService : IUIPermissionService
    {
        private readonly ILogger<UIPermissionService> _logger;
        private readonly UIPermissionDbHandle _uiPermissionDbHandle;
        public UIPermissionService(ILogger<UIPermissionService> logger, UIPermissionDbHandle uiPermissionDbHandle)
        {
            _logger = logger;
            _uiPermissionDbHandle = uiPermissionDbHandle;
        }
        public async Task<IActionResult> findByEmplId(string emplId)
        {
            try
            {
                List<EmployeeInfo> employeeInfos = await _uiPermissionDbHandle.FindByEmplId(emplId);
                if (employeeInfos == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {

                    return new JsonResult(ResultData.Success(employeeInfos));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findByEmplId");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findByPermissionsType(string permissionsType)
        {
            try
            {
                List<PermissionsType> permissionsTypes = await _uiPermissionDbHandle.findByPermissionsType(permissionsType);
                if (permissionsTypes == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(permissionsTypes));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findByPermissionsType");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> savePermissionsType(PermissionsType permissionsType)
        {
            try
            {
                List<PermissionsType> permissionsTypes = await _uiPermissionDbHandle.findByPermissionsType(permissionsType.permissions_type);
                if (permissionsTypes == null || permissionsTypes.Count == 0)
                {
                    Boolean result = await _uiPermissionDbHandle.savePermissionsType(permissionsType);
                    return new JsonResult(ResultData.Success(result, "Data saved successfully."));
                }
                else
                {
                    return new JsonResult(ResultData.Fail(2013, "Data save error."));
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in savePermissionsType");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> deletePermissionsType(long id)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.deletePermissionsType(id);
                return new JsonResult(ResultData.Success(result, "Data delete successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deletePermissionsType");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findInternalPermissions(InternalPermissions internalPermission)
        {
            try
            {
                List<InternalPermissions> internalPermissions = await _uiPermissionDbHandle.findInternalPermissions(
                    internalPermission.empl_id, internalPermission.permissions_type);
                if (internalPermissions == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {

                    return new JsonResult(ResultData.Success(internalPermissions, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findInternalPermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> QueryAuthority(string emplId)
        {
            try
            {
                List<PageAuthority> authorities = new List<PageAuthority>();
                List<InternalPermissions> internalPermissions = await _uiPermissionDbHandle.findInternalPermissions(emplId, null);
                if (internalPermissions == null)
                {
                    List<EmployeeInfo> employeeInfos = await _uiPermissionDbHandle.FindByEmplId(emplId);
                    if (employeeInfos != null)
                    {
                        EmployeeInfo employeeInfo = employeeInfos[0];
                        InternalPermissions internalPermission = new InternalPermissions();
                        internalPermission.permissions_type = "employee";
                        internalPermission.empl_id = employeeInfo.emplid;
                        internalPermission.name_c = employeeInfo.name;
                        internalPermission.name_e = employeeInfo.name_a;
                        internalPermission.dept_id = employeeInfo.deptid;
                        internalPermission.mail_id = employeeInfo.email_address_a;
                        await _uiPermissionDbHandle.saveInternalPermissions(internalPermission);
                    }
                    authorities = await _uiPermissionDbHandle.QueryAuthority(emplId);
                }
                else
                {
                    InternalPermissions internalPermission = internalPermissions[0];
                    if (internalPermission.permissions_type == "admin")
                    {
                        authorities = await _uiPermissionDbHandle.QueryAllAuthority();
                    }
                    else
                    {
                        authorities = await _uiPermissionDbHandle.QueryAuthority(emplId);
                    }
                }

                List<string> pageGroups = authorities.Select(a => a.pagegroup).OfType<string>().Distinct().ToList();
                List<object> menuList = new List<object>();
                foreach (string pageGroup in pageGroups)
                {
                    List<PageAuthority> pageAuthorities = authorities.Where(a => a.pagegroup == pageGroup).ToList();
                    pageAuthorities = pageAuthorities.OrderBy(a => a.seq).ToList();
                    Dictionary<string, object> newMenu = new Dictionary<string, object>();
                    string parentPageId = pageGroup.Split(".")[1];
                    if (pageGroup.Equals("menu.HO"))
                    {
                        if (pageAuthorities[0].view.Equals(1))
                        {
                            string[] paths = pageAuthorities[0].page_path.Split("/");
                            newMenu.Add("moduleTitle", pageGroup);
                            newMenu.Add("pageId", parentPageId);
                            newMenu.Add("selected", false);
                            newMenu.Add("routePath", pageAuthorities[0].page_path);
                            newMenu.Add("icon", paths[paths.Length - 1]);
                            newMenu.Add("class", paths[paths.Length - 1]);
                            newMenu.Add("title", pageGroup);

                            Dictionary<string, object> permission = new Dictionary<string, object>();
                            permission.Add("view", pageAuthorities[0].view == 1);
                            permission.Add("add", pageAuthorities[0].add == 1);
                            permission.Add("edit", pageAuthorities[0].edit == 1);
                            permission.Add("delete", pageAuthorities[0].delete == 1);
                            permission.Add("download", pageAuthorities[0].download == 1);

                            newMenu.Add("permission", permission);
                        }
                    }
                    else
                    {
                        List<object> liList = new List<object>();
                        foreach (PageAuthority pageAuthority in pageAuthorities)
                        {
                            if (pageAuthority.view == 1)
                            {
                                Dictionary<string, object> li = new Dictionary<string, object>();
                                string[] paths = pageAuthority.page_path.Split("/");
                                li.Add("title", pageAuthority.page_id);
                                li.Add("parentPageId", parentPageId);
                                li.Add("class", paths[paths.Length - 1]);
                                li.Add("routePath", pageAuthority.page_path);

                                Dictionary<string, object> permission = new Dictionary<string, object>();
                                permission.Add("view", pageAuthority.view == 1);
                                permission.Add("add", pageAuthority.add == 1);
                                permission.Add("edit", pageAuthority.edit == 1);
                                permission.Add("delete", pageAuthority.delete == 1);
                                permission.Add("download", pageAuthority.download == 1);
                                li.Add("permission", permission);
                                liList.Add(li);
                            }
                        }
                        newMenu.Add("moduleTitle", pageGroup);
                        newMenu.Add("icon", pageAuthorities[0].icon);
                        newMenu.Add("pageId", parentPageId);
                        newMenu.Add("selected", false);
                        newMenu.Add("li", liList);
                    }
                    menuList.Add(newMenu);
                }
                return new JsonResult(ResultData.Success(menuList, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in QueryAuthority");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> QueryAllAuthority()
        {
            try
            {
                List<PageAuthority> pageAuthorities = await _uiPermissionDbHandle.QueryAllAuthority();
                if (pageAuthorities == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(pageAuthorities, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in QueryAllAuthority");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findInternalPermissionsByEmplId(string emplId)
        {
            try
            {
                List<InternalPermissions> internalPermissions = await _uiPermissionDbHandle.findInternalPermissionsByEmplId(emplId);
                if (internalPermissions == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(internalPermissions, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findInternalPermissionsByEmplId");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> saveInternalPermissions(InternalPermissions internalPermissions)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.saveInternalPermissions(internalPermissions);
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in saveInternalPermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> deleteInternalPermissions(long id)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.deleteInternalPermissions(id);
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deleteInternalPermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findPagePermissions(string pageId, string PermissionsType)
        {
            try
            {
                List<PagePermissions> pagePermissions = await _uiPermissionDbHandle.findPagePermissions(pageId, PermissionsType);
                if (pagePermissions == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(pagePermissions, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPagePermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }
        public async Task<IActionResult> savePagePermissions(PagePermissions pagePermissions)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.savePagePermissions(pagePermissions);
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in savePagePermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }
        public async Task<IActionResult> updatePagePermissions(PagePermissions pagePermissions)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.updatePagePermissions(pagePermissions);
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in updatePagePermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> deletePagePermissions(long id)
        {
            try
            {
                Boolean result = await _uiPermissionDbHandle.deletePagePermissions(id);
                return new JsonResult(ResultData.Success(result, "success"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deletePagePermissions");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findPageIds()
        {
            try
            {
                List<PageId> pageIds = await _uiPermissionDbHandle.findPageIds();
                if (pageIds == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(pageIds, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPageIds");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

        public async Task<IActionResult> findPageInfos()
        {
            try
            {
                List<PageInfo> pageInfos = await _uiPermissionDbHandle.findPageInfos();
                if (pageInfos == null)
                {
                    return new JsonResult(ResultData.Fail(2001, "Data not found."));
                }
                else
                {
                    return new JsonResult(ResultData.Success(pageInfos, "success"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPageInfos");
                return new JsonResult(ResultData.Fail(2008, ex.Message));
            }
        }

    }
}