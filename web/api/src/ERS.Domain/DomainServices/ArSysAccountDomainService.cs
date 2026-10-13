using ERS.DTO;
using ERS.DTO.ArSysAccount;
using ERS.DTO.Auditor;
using ERS.DTO.BDAccount;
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
    public class ArSysAccountDomainService : CommonDomainService, IArSysAccountDomainService
    {
        private IArSysAccountRepository _ArSysAccountRepository;
        private IObjectMapper _ObjectMapper;

        public ArSysAccountDomainService(
            IArSysAccountRepository ArSysAccountRepository,
            IObjectMapper ObjectMapper
        )
        {
            _ArSysAccountRepository = ArSysAccountRepository;
            _ObjectMapper = ObjectMapper;
        }

        /// <summary>
        /// AR系統科目查詢
        /// </summary>
        public async Task<Result<List<QueryArSysAccountDto>>> QueryPageArSysAccount(Request<ArSysAccountParamDto> request, bool nopage = false)
        {
            Result<List<QueryArSysAccountDto>> result = new Result<List<QueryArSysAccountDto>>();

            try
            {
                List<ArSysAccount> query = (await _ArSysAccountRepository.WithDetailsAsync())
                    .WhereIf(!string.IsNullOrEmpty(request.data.acctcode), w => w.acctcode == request.data.acctcode.Trim())
                    .WhereIf(!string.IsNullOrWhiteSpace(request.data.acctname), w => w.acctname != null &&
                        w.acctname.ToUpper().Contains(request.data.acctname.Trim().ToUpper()))
                    .WhereIf(!request.data.companyList.IsNullOrEmpty(), w => request.data.companyList.Contains(w.company))
                    .OrderBy(w => w.seq)
                    .ThenBy(w => w.acctcode)
                    .ToList();

                List<QueryArSysAccountDto> resultdata = _ObjectMapper.Map<List<ArSysAccount>, List<QueryArSysAccountDto>>(query);

                // 檢查是否有資料
                if (resultdata == null || !resultdata.Any())
                {
                    return ResultHelper.Success(new List<QueryArSysAccountDto>(), "Success");
                }

                // 列印時不需分頁
                if (nopage)
                {
                    return ResultHelper.Success(resultdata, "Success", resultdata.Count());
                }

                var pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                var pageSize = request.pageSize > 0 ? request.pageSize : 10;

                var pagedData = resultdata
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return ResultHelper.Success(pagedData, "Success", resultdata.Count());

            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result,ex.Message);
            }
        }

        /// <summary>
        /// AR系統科目添加
        /// </summary>
        public async Task<Result<string>> AddArSysAccount(ArSysAccountParamDto request, string userId)
        {
            Result<string> result = new Result<string>();

            try
            {
                // 確認必填欄位是否為空
                if (string.IsNullOrEmpty(request.acctcode) || string.IsNullOrEmpty(request.acctname)
                    || string.IsNullOrEmpty(request.company))
                {
                    return ResultHelper.Error(result, L["AddFail"]);
                }

                // 確認同公司別是否有相同的 會計代碼
                var checkExist = await _ArSysAccountRepository.GetArSysAccount(request.acctcode, request.company);
                if (checkExist != null)
                {
                    return ResultHelper.Error(result, L["AccountCodeExist"]);
                }

                // 取得當前排序最大直
                int nextSeq = (await _ArSysAccountRepository.GetAcctcodeByCompany(request.company))
                    .Select(x => x.seq)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                ArSysAccount arAccount = _ObjectMapper.Map<ArSysAccountParamDto, ArSysAccount>(request);
                arAccount.cuser = userId;
                arAccount.muser = userId;
                arAccount.cdate = System.DateTime.Now;
                arAccount.mdate = System.DateTime.Now;
                arAccount.seq = nextSeq;

                await _ArSysAccountRepository.InsertAsync(arAccount);
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// AR系統科目編輯
        /// </summary>
        public async Task<Result<string>> EditArSysAccount(ArSysAccountParamDto request, string userId)
        {
            Result<string> result = new Result<string>();

            try
            {
                // 確認必填欄位是否為空
                if (string.IsNullOrEmpty(request.acctcode) || string.IsNullOrEmpty(request.company))
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                // 確認是否有該筆資料
                var searchExist = await _ArSysAccountRepository.GetArSysAccount(request.acctcode, request.company);
                if (searchExist == null)
                {
                    return ResultHelper.Error(result, L["BDAccountNotFound"]);
                }

                // 更新
                searchExist.acctcode = request.acctcode;
                searchExist.acctname = request.acctname;
                searchExist.company = request.company;
                searchExist.mdate = DateTime.Now;
                searchExist.muser = userId;
                await _ArSysAccountRepository.UpdateAsync(searchExist);

                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// AR系統科目刪除
        /// </summary>
        public async Task<Result<string>> DeleteArSysAccount(ArSysAccountParamDto request)
        {
            Result<string> result = new Result<string>();

            try
            {
                // 確認必填欄位是否為空
                if (string.IsNullOrEmpty(request.acctcode) || string.IsNullOrEmpty(request.company))
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                // 確認是否有該筆資料
                var searchExist = await _ArSysAccountRepository.GetArSysAccount(request.acctcode, request.company);
                if (searchExist == null)
                {
                    return ResultHelper.Error(result, L["BDAccountNotFound"]);
                }

                await _ArSysAccountRepository.DeleteAsync(searchExist);
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 取得AR系統科目Excel數據
        /// </summary>
        public async Task<byte[]> GetArSysAccountExcel(Request<ArSysAccountParamDto> request)
        {
            if (request == null)
            {
                return null;
            }

            try
            {
                var query = await QueryPageArSysAccount(request, true);
                List<QueryArSysAccountDto> Araccounts = query.data;
                List<string> headers = new List<string>
                {
                    L["AccountCode1"],
                    L["AccountName1"],
                    L["Cuser"],
                    L["Cdate"],
                    L["Muser"],
                    L["Mdate"],
                    L["CompanyCode"]
                };
                List<object[]> rows = new List<object[]>();
                for (int i = 0; i < Araccounts.Count; i++)
                {
                    rows.Add(new object[]
                    {
                        Araccounts[i].acctcode,
                        Araccounts[i].acctname,
                        Araccounts[i].cuser,
                        Araccounts[i].cdate == null ? "" : Convert.ToDateTime(Araccounts[i].cdate).ToString("yyyy/MM/dd"),
                        Araccounts[i].muser,
                        Araccounts[i].mdate == null ? "" : Convert.ToDateTime(Araccounts[i].mdate).ToString("yyyy/MM/dd"),
                        Araccounts[i].company
                    });
                }

                return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 取得AR系統科目Excel導入數據
        /// </summary>
        public async Task<Result<ExcelDto<QueryArSysAccountDto>>> GetArSysAccountExcelData(Request<ArSysAccountParamDto> request)
        {
            Result<ExcelDto<QueryArSysAccountDto>> result = new Result<ExcelDto<QueryArSysAccountDto>>();

            // 這邊補上Excel導入邏輯

            return result;
        }
    }
}
