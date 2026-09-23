using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.BDExpenseDept;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Volo.Abp.ObjectMapping;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace ERS.DomainServices
{
    public class BDExpenseDeptDomainService : CommonDomainService, IBDExpenseDeptDomainService
    {
        private IBDExpenseDeptRepository _BDExpenseDeptRepository;
        private IObjectMapper _ObjectMapper;
        public BDExpenseDeptDomainService(
            IBDExpenseDeptRepository BDExpenseDeptRepository,
            IObjectMapper ObjectMapper
        )
        {
            _BDExpenseDeptRepository = BDExpenseDeptRepository;
            _ObjectMapper = ObjectMapper;
        }

        public async Task<Result<List<QueryBDExpenseDeptDto>>> GetPageBDExpenseDept(Request<QueryBDExpenseDeptDto> request)
        {
            Result<List<QueryBDExpenseDeptDto>> result = new Result<List<QueryBDExpenseDeptDto>>()
            {
                data = new List<QueryBDExpenseDeptDto>()
            };

            if (request == null)
            {
                result.message = "illegal request";
                result.status = 2;
                return result;
            }

            List<BDExpenseDept> query = (await _BDExpenseDeptRepository.WithDetailsAsync())
                        .WhereIf(!string.IsNullOrEmpty(request.data.company), w => w.company.ToUpper().Contains(request.data.company.Trim().ToUpper()))
                        .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid.ToUpper().Contains(request.data.deptid.Trim().ToUpper()))
                        .ToList();

            List<QueryBDExpenseDeptDto> resultdata = _ObjectMapper.Map<List<BDExpenseDept>, List<QueryBDExpenseDeptDto>>(query);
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

        public async Task<Result<string>> AddBDExpenseDept(QueryBDExpenseDeptDto request, string userId)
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

            BDExpenseDept hasExpenseDept = await _BDExpenseDeptRepository.GetBDExpenseDept(request.company, request.deptid, request.isvirtualdept);
            if (hasExpenseDept != null)
            {
                result.status = 2;
                result.message = L["DepartmentExists"];
                return result;
            }
            BDExpenseDept bdExpenseDept = _ObjectMapper.Map<QueryBDExpenseDeptDto, BDExpenseDept>(request);
            bdExpenseDept.cuser = userId;
            bdExpenseDept.muser = userId;
            bdExpenseDept.cdate = System.DateTime.Now;
            bdExpenseDept.mdate = System.DateTime.Now;
            await _BDExpenseDeptRepository.InsertAsync(bdExpenseDept);
            result.message = L["SaveSuccessMsg"];

            return result;
        }

        public async Task<Result<string>> EditBDExpenseDept(QueryBDExpenseDeptDto request, string userId)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            BDExpenseDept bdExpenseDept = await _BDExpenseDeptRepository.GetBDExpenseDept(request.company, request.deptid, request.isvirtualdept);
            if (bdExpenseDept != null) //有找到就更新
            {
                bdExpenseDept.company = request.company;
                bdExpenseDept.deptid = request.deptid;
                bdExpenseDept.isvirtualdept = request.isvirtualdept;
                bdExpenseDept.muser = userId;
                bdExpenseDept.mdate = System.DateTime.Now;
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
                await _BDExpenseDeptRepository.UpdateAsync(bdExpenseDept);
            }
            else //沒找到就新增
            {
                bdExpenseDept.cuser = userId;
                bdExpenseDept.muser = userId;
                bdExpenseDept.cdate = System.DateTime.Now;
                bdExpenseDept.mdate = System.DateTime.Now;
                await _BDExpenseDeptRepository.InsertAsync(bdExpenseDept);
                result.message = L["SaveSuccessMsg"];
            }

            return result;
        }

        public async Task<Result<string>> DeleteBDExpenseDept(List<Guid?> Ids)
        {
            Result<string> result = new Result<string>();
            List<BDExpenseDept> bdExpenseDept = await _BDExpenseDeptRepository.GetBDExpenseDeptByIds(Ids);
            foreach (var item in bdExpenseDept)
            {
                if (item == null)
                {
                    result.message = L["DeleteFail"] + "：" + L["DepartmentNotExists"];
                    result.status = 2;
                    return result;
                }
            }

            await _BDExpenseDeptRepository.DeleteManyAsync(bdExpenseDept);
            result.message = L["DeleteSuccess"];
            return result;
        }

        public async Task<byte[]> GetBDExpenseDeptExcelTemp()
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

        public async Task<byte[]> GetBDExpenseDeptExcelData(Request<QueryBDExpenseDeptDto> request)
        {
            if (request == null)
            {
                return null;
            }

            List<BDExpenseDept> query = (await _BDExpenseDeptRepository.WithDetailsAsync())
                    .WhereIf(!string.IsNullOrEmpty(request.data.company), w => w.company == request.data.company.Trim())
                    .WhereIf(!string.IsNullOrEmpty(request.data.deptid), w => w.deptid == request.data.deptid.Trim())
                    .ToList();

            List<string> headers = new List<string>
            {
                "#",
                L["company"],
                L["DeptId"],
                L["IsVirtualDept"]
            };
            List<object[]> rows = new List<object[]>();
            for (int i = 0; i < query.Count; i++)
            {
                rows.Add(new object[]
                {
                    "",
                    query[i].company,
                    query[i].deptid,
                    query[i].isvirtualdept
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }

        public async Task<Result<string>> BatchUploadBDExpenseDept(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();
            if (excelFile.ContentType == "application/vnd.ms-excel" || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile, 1);
                var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                {
                    company = s[0].ToString().Trim(),
                    deptid = s[1].ToString().Trim(),
                    isvirtualdept = s[2].ToString().Trim(),
                }).ToList();

                var processedItems = new HashSet<(string company, string deptid, string isvirtualdept)>();//去重
                List<BDExpenseDept> addBDExpenseDeptList = new();
                foreach (var item in list)
                {
                    var currentTuple = (item.company, item.deptid, item.isvirtualdept);
                    if (processedItems.Contains(currentTuple))
                    {
                        continue; //跳過重複資料
                    }
                    processedItems.Add(currentTuple); //紀錄已處理資料

                    BDExpenseDept BDExpenseDept = new()
                    {
                        company = item.company,
                        deptid = item.deptid,
                        isvirtualdept = item.isvirtualdept,
                        muser = userId,
                        mdate = DateTime.Now,
                    };
                    BDExpenseDept BDExpenseDept_Check = (await _BDExpenseDeptRepository.GetBDExpenseDept(item.company, item.deptid, item.isvirtualdept));
                    if (BDExpenseDept_Check == null) addBDExpenseDeptList.Add(BDExpenseDept);
                }
                if (addBDExpenseDeptList.Count > 0)
                    await _BDExpenseDeptRepository.InsertManyAsync(addBDExpenseDeptList);
                result.message = "success";
            }
            return result;
        }
    }
}
