using ERS.DTO;
using ERS.DTO.BDVirtualDepartments;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class BDVirtualDepartmentDomainService : CommonDomainService, IBDVirtualDepartmentDomainService
    {
        private IBDVirtualDeptRepository _BDVirtualDeptRepository;
        private IObjectMapper _ObjectMapper;
        public BDVirtualDepartmentDomainService(
            IBDVirtualDeptRepository BDVirtualDeptRepository,
            IObjectMapper ObjectMapper
        )
        {
            _BDVirtualDeptRepository = BDVirtualDeptRepository;
            _ObjectMapper = ObjectMapper;
        }

        public async Task<Result<List<QueryBDVirtualDepartmentsDto>>> GetPageBDVirtualDepartments(Request<QueryBDVirtualDepartmentsDto> request)
        {
            Result<List<QueryBDVirtualDepartmentsDto>> result = new Result<List<QueryBDVirtualDepartmentsDto>>()
            {
                data = new List<QueryBDVirtualDepartmentsDto>()
            };

            if (request == null)
            {
                result.message = "illegal request";
                result.status = 2;
                return result;
            }

            List<BDVirtualDept> query = (await _BDVirtualDeptRepository.WithDetailsAsync())
            .WhereIf(!request.data.companycode.IsNullOrEmpty(), w => request.data.companycode.Contains(w.company))
            .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid.ToUpper().Contains(request.data.deptid.Trim().ToUpper()))
            .ToList();

            List<QueryBDVirtualDepartmentsDto> resultdata = _ObjectMapper.Map<List<BDVirtualDept>, List<QueryBDVirtualDepartmentsDto>>(query);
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

        public async Task<Result<List<QueryBDVirtualDepartmentsDto>>> QueryGetDeptList(Request<QueryBDVirtualDepartmentsDto> request)
        {
            if (request == null)
            {
                return ResultHelper.Error<List<QueryBDVirtualDepartmentsDto>>(new Result<List<QueryBDVirtualDepartmentsDto>>());
            }

            List<BDVirtualDept> query = await _BDVirtualDeptRepository.GetAllVirtualDepts(request.data.company, request.data.deptid);
            List<QueryBDVirtualDepartmentsDto> resultdata = _ObjectMapper.Map<List<BDVirtualDept>, List<QueryBDVirtualDepartmentsDto>>(query);

            return ResultHelper.Success(resultdata);
        }
        public async Task<Result<string>> AddBDVirtualDepartment(QueryBDVirtualDepartmentsDto request, string userId)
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

            BDVirtualDept hasExpenseDept = await _BDVirtualDeptRepository.GetBDExpenseDept(request.company, request.deptid);
            if (hasExpenseDept != null)
            {
                result.status = 2;
                result.message = L["DepartmentExists"];
                return result;
            }

            BDVirtualDept bdExpenseDept = _ObjectMapper.Map<QueryBDVirtualDepartmentsDto, BDVirtualDept>(request);
            bdExpenseDept.cuser = userId;
            bdExpenseDept.muser = userId;
            bdExpenseDept.cdate = System.DateTime.Now;
            bdExpenseDept.mdate = System.DateTime.Now;
            await _BDVirtualDeptRepository.InsertAsync(bdExpenseDept);
            result.message = L["SaveSuccessMsg"];

            return result;
        }

        public async Task<Result<string>> EditBDVirtualDepartment(QueryBDVirtualDepartmentsDto request, string userId)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            BDVirtualDept bdExpenseDept = await _BDVirtualDeptRepository.GetBDExpenseDept(request.company, request.deptid);
            if (bdExpenseDept != null) //有找到就更新
            {
                bdExpenseDept.company = request.company;
                bdExpenseDept.deptid = request.deptid;
                bdExpenseDept.muser = userId;
                bdExpenseDept.mdate = System.DateTime.Now;
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
                await _BDVirtualDeptRepository.UpdateAsync(bdExpenseDept);
            }
            else //沒找到就新增
            {
                bdExpenseDept.cuser = userId;
                bdExpenseDept.muser = userId;
                bdExpenseDept.cdate = System.DateTime.Now;
                bdExpenseDept.mdate = System.DateTime.Now;
                await _BDVirtualDeptRepository.InsertAsync(bdExpenseDept);
                result.message = L["SaveSuccessMsg"];
            }

            return result;
        }

        public async Task<Result<string>> DeleteBDVirtualDepartment(List<Guid?> Ids)
        {
            Result<string> result = new Result<string>();
            List<BDVirtualDept> bdExpenseDept = await _BDVirtualDeptRepository.GetBDExpenseDeptByIds(Ids);
            foreach (var item in bdExpenseDept)
            {
                if (item == null)
                {
                    result.message = L["DeleteFail"] + "：" + L["DepartmentNotExists"];
                    result.status = 2;
                    return result;
                }
            }

            await _BDVirtualDeptRepository.DeleteManyAsync(bdExpenseDept);
            result.message = L["DeleteSuccess"];
            return result;
        }

        public async Task<byte[]> GetBDVirtualDepartmentExcelTemp()
        {
            List<string> headers = new List<string>
            {
                "* " + L["company"],
                "* " + L["DeptId"],
                "* " + L["IsVirtualDept"]
            };
            List<object[]> rows = new List<object[]>
            {
                new object[] { "WHQ", "MLL1", "N" },
                new object[] { "WHQ", "MLL2", "N" },
                new object[] { "WHQ", "VLL1", "Y" }
            };

            return await Task.FromResult(NPOIHelper.CreateExcelBytes(headers, rows, "sheet"));
        }

        public async Task<byte[]> GetBDVirtualDepartmentExcelData(Request<QueryBDVirtualDepartmentsDto> request)
        {
            if (request == null)
            {
                return null;
            }

            // 只查找虛擬部門
            List<BDVirtualDept> query = (await _BDVirtualDeptRepository.WithDetailsAsync())
                   .WhereIf(!request.data.companycode.IsNullOrEmpty(), w => request.data.companycode.Contains(w.company))
                    .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid == request.data.deptid.Trim())
                    .ToList();

            List<string> headers = new List<string>
            {
                "#",
                L["company"],
                L["DeptId"],
            };
            List<object[]> rows = new List<object[]>();
            for (int i = 0; i < query.Count; i++)
            {
                rows.Add(new object[]
                {
                    "",
                    query[i].company,
                    query[i].deptid
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }

        public async Task<Result<string>> BatchUploadBDVirtualDepartment(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();
            if (excelFile.ContentType == "application/vnd.ms-excel" || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile, 1);
                var list = dt.Rows.Cast<DataRow>()
                .Where(s => s[2].ToString().Trim() == "Y")
                .Select((s, i) => new
                {
                    company = s[0].ToString().Trim(),
                    deptid = s[1].ToString().Trim(),
                    isvirtualdept = s[2].ToString().Trim(),
                }).ToList();

                var processedItems = new HashSet<(string company, string deptid, string isvirtualdept)>();//去重
                List<BDVirtualDept> addBDExpenseDeptList = new();
                foreach (var item in list)
                {
                    var currentTuple = (item.company, item.deptid, item.isvirtualdept);
                    if (processedItems.Contains(currentTuple))
                    {
                        continue; //跳過重複資料
                    }
                    processedItems.Add(currentTuple); //紀錄已處理資料

                    BDVirtualDept BDExpenseDept = new()
                    {
                        company = item.company,
                        deptid = item.deptid,
                        muser = userId,
                        mdate = DateTime.Now,
                    };
                    BDVirtualDept BDExpenseDept_Check = (await _BDVirtualDeptRepository.GetBDExpenseDept(item.company, item.deptid));
                    if (BDExpenseDept_Check == null) addBDExpenseDeptList.Add(BDExpenseDept);
                }
                if (addBDExpenseDeptList.Count > 0)
                    await _BDVirtualDeptRepository.InsertManyAsync(addBDExpenseDeptList);
                result.message = "success";
            }
            return result;
        }
    }
}
