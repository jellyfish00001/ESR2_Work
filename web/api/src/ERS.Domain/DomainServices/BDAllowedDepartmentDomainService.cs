using ERS.DTO;
using ERS.DTO.BDAllowedDepartments;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class BDAllowedDepartmentDomainService : CommonDomainService, IBDAllowedDepartmentDomainService
    {
        private IBDAllowedDeptRepository _BDAllowedDeptRepository;
        private IObjectMapper _ObjectMapper;
        private IEmpOrgRepository _EmpOrgRepository;
        private IBDVirtualDeptRepository _BDVirtualDeptRepository;
        public BDAllowedDepartmentDomainService(
            IBDAllowedDeptRepository bdAllowedDeptRepository,
            IObjectMapper objectMapper,
            IEmpOrgRepository emporgRepository,
            IBDVirtualDeptRepository bDVirtualDeptRepository
        )
        {
            _BDAllowedDeptRepository = bdAllowedDeptRepository;
            _ObjectMapper = objectMapper;
            _EmpOrgRepository = emporgRepository;
            _BDVirtualDeptRepository = bDVirtualDeptRepository;
        }
        /// <summary>
        /// 查詢
        /// </summary>
        public async Task<Result<List<QueryBDAllowedDepartmentsDto>>> GetPageBDAllowedDepartments(Request<QueryBDAllowedDepartmentsDto> request)
        {
            Result<List<QueryBDAllowedDepartmentsDto>> result = new Result<List<QueryBDAllowedDepartmentsDto>>()
            {
                data = new List<QueryBDAllowedDepartmentsDto>()
            };

            if (request == null)
            {
                result.message = "illegal request";
                result.status = 2;
                return result;
            }

            List<BDAllowedDept> query = (await _BDAllowedDeptRepository.WithDetailsAsync())
            .WhereIf(!request.data.companycode.IsNullOrEmpty(), w => request.data.companycode.Contains(w.company))
            .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid.ToUpper().Contains(request.data.deptid.Trim().ToUpper()))
            .ToList();

            List<QueryBDAllowedDepartmentsDto> resultdata = _ObjectMapper.Map<List<BDAllowedDept>, List<QueryBDAllowedDepartmentsDto>>(query);
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            int count = query.Count;
            result.data = resultdata.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            return result;
        }
        /// <summary>
        /// 手動新增部門
        /// </summary>
        public async Task<Result<string>> AddBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId)
        {
            Result<string> result = new Result<string>();

            if (string.IsNullOrEmpty(request.company))
            {
                result.status = 2;
                result.message = L["CompanyNotEmpty"];
                return result;
            }
            if (string.IsNullOrEmpty(request.deptid))
            {
                result.status = 2;
                result.message = L["DepartmentNotEmpty"];
                return result;
            }
            if (string.IsNullOrEmpty(request.deptname))
            {
                result.status = 2;
                result.message = L["DeptNameNotEmpty"];
                return result;
            }

            //判断新增白名单部门是否存在
            BDAllowedDept hasExpenseDept = await _BDAllowedDeptRepository.GetBDExpenseDept(request.company, request.deptid);
            if (hasExpenseDept != null)
            {
                result.status = 2;
                result.message = L["DepartmentExists"];
                return result;
            }

            BDAllowedDept bdExpenseDept = _ObjectMapper.Map<QueryBDAllowedDepartmentsDto, BDAllowedDept>(request);
            bdExpenseDept.cuser = userId;
            bdExpenseDept.muser = userId;
            bdExpenseDept.cdate = System.DateTime.Now;
            bdExpenseDept.mdate = System.DateTime.Now;
            await _BDAllowedDeptRepository.InsertAsync(bdExpenseDept);
            result.message = L["SaveSuccessMsg"];

            return result;
        }
        /// <summary>
        /// 編輯更新(目前無開放)
        /// </summary>
        public async Task<Result<string>> EditBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId)
        {
            Result<string> result = new Result<string>();

            //判断部门别是否存在emp_org
            EmpOrg deptInfo = (await _EmpOrgRepository.WithDetailsAsync()).Where(w => w.deptid.ToUpper() == request.deptid.ToUpper()).AsNoTracking().FirstOrDefault();
            if (deptInfo == null)
            {
                result.status = 2;
                result.message = L["DepartmentNotExists"];
                return result;
            }

            BDAllowedDept bdExpenseDept = await _BDAllowedDeptRepository.GetBDExpenseDept(request.company, request.deptid);
            if (bdExpenseDept != null) //有找到就更新
            {
                bdExpenseDept.company = request.company;
                bdExpenseDept.deptid = request.deptid;
                bdExpenseDept.deptname = request.deptname ?? string.Empty;
                bdExpenseDept.muser = userId;
                bdExpenseDept.mdate = System.DateTime.Now;
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
                await _BDAllowedDeptRepository.UpdateAsync(bdExpenseDept);
            }
            else //沒找到就新增
            {
                bdExpenseDept.cuser = userId;
                bdExpenseDept.muser = userId;
                bdExpenseDept.cdate = System.DateTime.Now;
                bdExpenseDept.mdate = System.DateTime.Now;
                await _BDAllowedDeptRepository.InsertAsync(bdExpenseDept);
                result.message = L["SaveSuccessMsg"];
            }

            return result;
        }
        /// <summary>
        /// 刪除
        /// </summary>
        public async Task<Result<string>> DeleteBDAllowedDepartment(List<Guid?> Ids)
        {
            Result<string> result = new Result<string>();
            List<BDAllowedDept> bdExpenseDept = await _BDAllowedDeptRepository.GetBDExpenseDeptByIds(Ids);
            foreach (var item in bdExpenseDept)
            {
                if (item == null)
                {
                    result.message = L["DeleteFail"] + "：" + L["DepartmentNotExists"];
                    result.status = 2;
                    return result;
                }
            }

            await _BDAllowedDeptRepository.DeleteManyAsync(bdExpenseDept);
            result.message = L["DeleteSuccess"];
            return result;
        }
        /// <summary>
        /// 大量上傳範本
        /// </summary>
        public async Task<byte[]> GetBDAllowedDepartmentExcelTemp()
        {
            List<string> headers = new List<string>
            {
                "* " + L["company"],
                "* " + L["DeptId"],
                "* " + L["DeptName"]
            };
            List<object[]> rows = new List<object[]>
            {
                new object[] { "WHQ", "MLL1", "Sample Dept 1" },
                new object[] { "WHQ", "MLL2", "Sample Dept 2" },
                new object[] { "WHQ", "VLL1", "Sample Dept 3" }
            };

            return await Task.FromResult(NPOIHelper.CreateExcelBytes(headers, rows, "sheet"));
        }
        /// <summary>
        /// 下載
        /// </summary>
        public async Task<byte[]> GetBDAllowedDepartmentExcelData(Request<QueryBDAllowedDepartmentsDto> request)
        {
            if (request == null)
            {
                return null;
            }

            // 只查找虛擬部門
            List<BDAllowedDept> query = (await _BDAllowedDeptRepository.WithDetailsAsync())
                     .WhereIf(!request.data.companycode.IsNullOrEmpty(), w => request.data.companycode.Contains(w.company))
                    .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid == request.data.deptid.Trim())
                    .ToList();

            List<string> headers = new List<string>
            {
                L["company"],
                L["DeptId"],
                L["DeptName"],
            };
            List<object[]> rows = new List<object[]>();
            for (int i = 0; i < query.Count; i++)
            {
                rows.Add(new object[]
                {
                    query[i].company,
                    query[i].deptid,
                    query[i].deptname ?? string.Empty
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }
        /// <summary>
        /// 大量上傳新增
        /// </summary>
        public async Task<Result<string>> BatchUploadBDAllowedDepartment(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();
            if (excelFile.ContentType == "application/vnd.ms-excel" || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile, 1);
                var list = dt.Rows.Cast<DataRow>()
                    .Select((s, i) => new
                    {
                        company = s[0].ToString().Trim(),
                        deptid = s[1].ToString().Trim(),
                        deptname = s[2].ToString().Trim(),
                    })
                    .Where(s => !string.IsNullOrEmpty(s.company) && !string.IsNullOrEmpty(s.deptid))
                    .ToList();

                var processedItems = new HashSet<(string company, string deptid)>();//去重
                List<BDAllowedDept> addBDExpenseDeptList = new();
                foreach (var item in list)
                {
                    if (processedItems.Contains((item.company, item.deptid)))
                        continue;
                    processedItems.Add((item.company, item.deptid));

                    BDAllowedDept BDExpenseDept = new()
                    {
                        company = item.company,
                        deptid = item.deptid,
                        deptname = item.deptname ?? string.Empty,
                        muser = userId,
                        mdate = DateTime.Now,
                    };
                    BDAllowedDept BDExpenseDept_Check = (await _BDAllowedDeptRepository.GetBDExpenseDept(item.company, item.deptid));
                    if (BDExpenseDept_Check == null) addBDExpenseDeptList.Add(BDExpenseDept);
                }
                if (addBDExpenseDeptList.Count > 0)
                    await _BDAllowedDeptRepository.InsertManyAsync(addBDExpenseDeptList);
                result.message = "success";
            }
            return result;
        }
    }
}