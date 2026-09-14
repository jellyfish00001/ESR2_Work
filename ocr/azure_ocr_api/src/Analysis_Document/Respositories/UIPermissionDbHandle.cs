using Analysis_Document.Models.UIPermission;
using azure_ocr_api.src.Analysis_Document.DTOs;

namespace Analysis_Document.Respositories
{
    public class UIPermissionDbHandle
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UIPermissionDbHandle> _logger;
        public UIPermissionDbHandle(AppDbContext context, ILogger<UIPermissionDbHandle> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<EmployeeInfo>> FindByEmplId(string emplId)
        {
            try
            {
                var sql = @"SELECT pkid, batchid, bu, bg, site, plant, location, company, emplid, name, 
                           name_a, sal_location_a, deptid, emailid, email_address_a, phone_a, supervisor_id, last_updt_dt, batch_id, version_id
                           FROM employeeinfo_wag1 WHERE emplid = {0}";
                List<EmployeeInfo> result = await _context.MyFromSqlRawAsync<EmployeeInfo>(sql, emplId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findByEmplId");
                return new List<EmployeeInfo>();
            }
        }

        public async Task<List<PermissionsType>> findByPermissionsType(string permissionsType)
        {
            try
            {
                var sql = "";
                if (string.IsNullOrEmpty(permissionsType))
                {
                     sql = @"SELECT id, permissions_type, permissions_value, create_user, create_time FROM permissionstype ";
                }else
                {
                      sql = @"SELECT id, permissions_type, permissions_value, create_user, create_time FROM permissionstype WHERE permissions_type = {0}";
                }
               
                List<PermissionsType> result = await _context.MyFromSqlRawAsync<PermissionsType>(sql, permissionsType);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findByPermissionsType");
                return new List<PermissionsType>();
            }
        }

        public async Task<Boolean> savePermissionsType(PermissionsType permissionsType)
        {
            try
            {
                var sql = @"INSERT INTO permissionstype(permissions_type, create_user, create_time, permissions_value) 
                VALUES ({0}, {1}, {2}, {3})";
                if (permissionsType?.permissions_type == null || permissionsType?.create_user == null)
                {
                    throw new ArgumentNullException("permissionsType.permissions_type or emplId is null");
                }
                await _context.MyExecuteSqlRawAsync(sql, permissionsType.permissions_type, permissionsType?.create_user,
                DateTime.Now.ToUniversalTime(), permissionsType.permissions_type);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in savePermissionsType");
                return false;
            }
        }

        public async Task<Boolean> deletePermissionsType(long id)
        {
            try
            {
                var sql = @"DELETE FROM permissionstype WHERE id = {0}";
                await _context.MyExecuteSqlRawAsync(sql, id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deletePermissionsType");
                return false;
            }
        }

        public async Task<List<InternalPermissions>> findInternalPermissions(string emplId, string permissionsType)
        {
            try
            {
                var sql="";
                if (permissionsType != null && emplId != null)
                {
                    sql = @"SELECT id, permissions_type, empl_id, name_c, create_user, create_time, name_e, dept_id, mail_id
                            FROM internalpermissions
                            WHERE empl_id = {0} AND permissions_type = {1}";
                }else if (permissionsType == null && emplId != null){
                    sql = @"SELECT id, permissions_type, empl_id, name_c, create_user, create_time, name_e, dept_id, mail_id
                            FROM internalpermissions
                            WHERE empl_id = {0}";
                }else if (permissionsType != null && emplId == null){
                    sql = @"SELECT id, permissions_type, empl_id, name_c, create_user, create_time, name_e, dept_id, mail_id
                            FROM internalpermissions
                            WHERE permissions_type = {0}";
                }else{
                    sql = @"SELECT id, permissions_type, empl_id, name_c, create_user, create_time, name_e, dept_id, mail_id
                            FROM internalpermissions";  
                }
                
                List<InternalPermissions> result = permissionsType != null 
                    ? await _context.MyFromSqlRawAsync<InternalPermissions>(sql, emplId ?? string.Empty, permissionsType ?? string.Empty) 
                    : await _context.MyFromSqlRawAsync<InternalPermissions>(sql, emplId ?? string.Empty);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findInternalPermissions");
                return new List<InternalPermissions>();
            }
        }

        public async Task<List<PageAuthority>> QueryAuthority(string emplId)
        {
            try
            {
                var sql = @"select t.page_id,max(t.view) as view,max(t.add) as add,max(t.edit) as edit,max(t.delete) as delete,
                max(download) as download,t.page_path,t.seq,t.icon,t.pagegroup from (select a.page_id,a.view,a.add,a.edit,
            a.delete,a.download,b.page_path,a.seq,a.icon,substr(a.page_id,0,position('.' in a.page_id))||substr(a.page_id,
            position('.' in a.page_id),3) as pagegroup from pagepermissions a,pageinfo b where a.permissions_type='*' 
            and a.view>0 and a.page_id=b.page_id and b.enable=1 
            union 
            select c.page_id,c.view,c.add,c.edit,c.delete,c.download,d.page_path,c.seq,c.icon,substr(c.page_id,0,position(
            '.' in c.page_id))||substr(c.page_id,position('.' in c.page_id),3) as pagegroup from internalpermissions a,
            permissionstype b,pagepermissions c,pageinfo d where 1=1 and a.empl_id={0} and a.permissions_type=b.permissions_value 
            and a.permissions_type=c.permissions_type and c.view>0 and c.page_id=d.page_id and d.enable=1 
            union 
            select b.page_id,b.view,b.add,b.edit,b.delete,b.download,a.page_path,b.seq,b.icon,substr(b.page_id,0,position(
            '.' in b.page_id))||substr(b.page_id,position('.' in b.page_id),3) as pagegroup from pagepermissions b,pageinfo a 
            where exists (select 1 from internalpermissions where empl_id={0} and permissions_type='admin') and b.view>0 
            and b.page_id=a.page_id and a.enable=1) as t group by t.page_id,t.page_path,t.seq,t.icon,t.pagegroup order by t.seq";
                List<PageAuthority> result = await _context.MyFromSqlRawAsync<PageAuthority>(sql, emplId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in QueryAuthority");
                return new List<PageAuthority>();
            }
        }
        public async Task<List<PageAuthority>> QueryAllAuthority()
        {
            try
            {
                var sql = @"select page_id,substr(page_id,0,position('.' in page_id))||substr(page_id,position('.' 
                            in page_id),3) as pagegroup,page_icon as icon,page_path,cast(page_order as integer) as seq,
                            1 as view,1 as add,1 as edit,1 as delete,1 as download from pageinfo where enable=1 order by page_order";
                List<PageAuthority> result = await _context.MyFromSqlRawAsync<PageAuthority>(sql);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in QueryAllAuthority");
                return new List<PageAuthority>();
            }
        }

        public async Task<List<InternalPermissions>> findInternalPermissionsByEmplId(string emplId)
        {
            try
            {
                var sql = @"SELECT id, permissions_type, empl_id, name_c, create_user, create_time, name_e, dept_id, mail_id
                            FROM internalpermissions
                            WHERE empl_id = {0}";
                List<InternalPermissions> result = await _context.MyFromSqlRawAsync<InternalPermissions>(sql, emplId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findInternalPermissionsByEmplId");
                return new List<InternalPermissions>();
            }
        }

        public async Task<Boolean> saveInternalPermissions(InternalPermissions internalPermissions)
        {
            try
            {
                var sql = @"INSERT INTO internalpermissions(permissions_type, empl_id, name_c, create_user, 
                create_time, name_e, dept_id, mail_id) 
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7})";
                if (internalPermissions?.permissions_type == null || internalPermissions.empl_id == null)
                {
                    throw new ArgumentNullException("internalPermissions.permissions_type or emplId is null");
                }
                await _context.MyExecuteSqlRawAsync(sql, 
                    internalPermissions?.permissions_type ?? string.Empty,
                    internalPermissions?.empl_id ?? string.Empty,
                    internalPermissions?.name_c ?? string.Empty,
                    internalPermissions?.create_user ?? string.Empty,
                    internalPermissions?.create_time == default ? DateTime.UtcNow : internalPermissions?.create_time ?? DateTime.UtcNow,
                    internalPermissions?.name_e ?? string.Empty,
                    internalPermissions?.dept_id ?? string.Empty,
                    internalPermissions?.mail_id ?? string.Empty
                );
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in saveInternalPermissions");
                return false;
            }
        }

        public async Task<Boolean> deleteInternalPermissions(long id)
        {
            try {
                var sql = @"DELETE FROM internalpermissions WHERE id = {0}";
                await _context.MyExecuteSqlRawAsync(sql, id);
                return true;
            } catch (Exception ex) {
                _logger.LogError(ex, "Error in deleteInternalPermissions");
                return false;
            }
        }
        public async Task<List<PagePermissions>> findPagePermissions(string pageId, string PermissionsType)
        {
            try
            {
                var sql = "";
                List<PagePermissions> result= new List<PagePermissions>();
                if (string.IsNullOrEmpty(pageId) && string.IsNullOrEmpty(PermissionsType))
                {
                    sql = @"SELECT id, page_id, permissions_type, create_user,create_time, view, add, edit, delete, download, page_path, seq, icon
                            FROM pagepermissions";
                    result = await _context.MyFromSqlRawAsync<PagePermissions>(sql);
                }
                else if (string.IsNullOrEmpty(PermissionsType))
                {
                    sql = @"SELECT id, page_id, permissions_type, create_user,create_time, view, add, edit, delete, download, page_path, seq, icon
                            FROM pagepermissions
                            WHERE page_id = {0}";
                    result = await _context.MyFromSqlRawAsync<PagePermissions>(sql, pageId);
                }
                else if (string.IsNullOrEmpty(pageId))
                {
                    sql = @"SELECT id, page_id, permissions_type, create_user,create_time, view, add, edit, delete, download, page_path, seq, icon
                            FROM pagepermissions
                            WHERE permissions_type = {0}";
                    result = await _context.MyFromSqlRawAsync<PagePermissions>(sql, PermissionsType);
                }
                else
                {
                    sql = @"SELECT id, page_id, permissions_type, create_user,create_time, view, add, edit, delete, download, page_path, seq, icon
                            FROM pagepermissions
                            WHERE page_id = {0} AND permissions_type = {1}";
                    result = await _context.MyFromSqlRawAsync<PagePermissions>(sql, pageId, PermissionsType);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPagePermissions");
                return new List<PagePermissions>();
            }
        }

        public async Task<Boolean> savePagePermissions(PagePermissions pagePermissions)
        {
            try
            {
                var sql = @"INSERT INTO pagepermissions(page_id, permissions_type, create_user, create_time, view, add, edit, delete, download, page_path, seq, icon) 
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11})";
                if (pagePermissions?.page_id == null || pagePermissions?.create_user == null)
                {
                    throw new ArgumentNullException("pagePermissions.page_id or emplId is null");
                }
                await _context.MyExecuteSqlRawAsync(sql, 
                    pagePermissions?.page_id ?? string.Empty, 
                    pagePermissions?.permissions_type ?? string.Empty, 
                    pagePermissions?.create_user ?? string.Empty,
                    pagePermissions?.create_time == default ? DateTime.UtcNow : pagePermissions?.create_time ?? DateTime.UtcNow,
                    pagePermissions?.view ?? 0,
                    pagePermissions?.add ?? 0,
                    pagePermissions?.edit ?? 0,
                    pagePermissions?.delete ?? 0,
                    pagePermissions?.download ?? 0,
                    pagePermissions?.page_path ?? string.Empty,
                    pagePermissions?.seq ?? 0,
                    pagePermissions?.icon ?? string.Empty
                );
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in savePagePermissions");
                return false;
            }
        }
        public async Task<Boolean> updatePagePermissions(PagePermissions pagePermissions)
        {
            try
            {
                var sql = @"UPDATE pagepermissions SET view = {0}, add = {1}, edit = {2}, delete = {3}, download = {4}, page_path = {5}, seq = {6}, icon = {7} 
                            , create_time = now(), create_user = {9}
                            WHERE id = {8}";
                if (pagePermissions?.id == null || pagePermissions?.create_user == null)
                {
                    throw new ArgumentNullException("pagePermissions.id or emplId is null");
                }
                await _context.MyExecuteSqlRawAsync(
                    sql,
                    pagePermissions?.view ?? 0,
                    pagePermissions?.add ?? 0,
                    pagePermissions?.edit ?? 0,
                    pagePermissions?.delete ?? 0,
                    pagePermissions?.download ?? 0,
                    pagePermissions?.page_path ?? string.Empty,
                    pagePermissions?.seq ?? 0,
                    pagePermissions?.icon ?? string.Empty,
                    pagePermissions?.id ?? 0,
                    pagePermissions?.create_user ?? string.Empty
                );
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in updatePagePermissions");
                return false;
            }
        }
        public async Task<Boolean> deletePagePermissions(long id)
        {
            try
            {
                var sql = @"DELETE FROM pagepermissions WHERE id = {0}";
                await _context.MyExecuteSqlRawAsync(sql, id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deletePagePermissions");
                return false;
            }
        }
        public async Task<List<PageId>> findPageIds()
        {
            try
            {
                var sql = @"select distinct a.page_id,a.seq from pagepermissions a,pageinfo b where 
                        a.page_id=b.page_id and b.enable=1 order by seq";
                List<PageId> result = await _context.MyFromSqlRawAsync<PageId>(sql);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPageIds");
                return new List<PageId>();
            }
        }
        public async Task<List<PageInfo>> findPageInfos()
        {
            try
            {
                var sql = @"SELECT id, page_id, page_path, page_order, page_icon, 
                enable
                 FROM pageinfo 
                            WHERE enable = 1 ORDER BY page_order";
                List<PageInfo> result = await _context.MyFromSqlRawAsync<PageInfo>(sql);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in findPageInfos");
                return new List<PageInfo>();
            }
        }


    }
}