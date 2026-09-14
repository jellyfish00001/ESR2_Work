using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    /// <summary>
    /// 簽核主管Auditor維護（BD04）
    /// </summary>
    public class AuditorDomainService : CommonDomainService, IAuditorDomainService
    {
        private IApprovalAuditRepository _EFormAuditRepository;
        private IBDFormRepository _bdformRepository;
        private IApprovalFlowRepository _approvalFlowRepository;
        private ICashHeadRepository _cashHeadRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IObjectMapper _ObjectMapper;
        public AuditorDomainService(
            IApprovalAuditRepository EFormAuditRepository,
            IBDFormRepository BDformRepository,
            IApprovalFlowRepository approvalFlowRepository,
            ICashHeadRepository cashHeadRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IObjectMapper ObjectMapper
        )
        {
            _EFormAuditRepository = EFormAuditRepository;
            _bdformRepository = BDformRepository;
            _approvalFlowRepository = approvalFlowRepository;
            _cashHeadRepository = cashHeadRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _ObjectMapper = ObjectMapper;
        }
        public async Task<Result<List<AuditorDto>>> GetPageAuditors(Request<AuditorParamsDto> request)
        {
            Result<List<AuditorDto>> result = new Result<List<AuditorDto>>();

            // 将表单列表缓存为字典，提高查询效率
            var formDict = (await _bdformRepository.WithDetailsAsync())
                .ToDictionary(a => a.FormCode, a => a.FormName);

            // 查询 Audit 数据
            var auditQuery = (await _EFormAuditRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(request.data.formcode), w => w.formcode == request.data.formcode)
                .WhereIf(!string.IsNullOrEmpty(request.data.emplid), w => w.emplid == request.data.emplid)
                .Where(w => request.data.companyList.Contains(w.company))
                .Select(w => new AuditorDto
                {
                    Id = w.Id,
                    formcode = w.formcode,
                    emplid = w.emplid,
                    Name = w.Name,
                    auditid = w.auditid,
                    AuditName = w.AuditName,
                    sdate = w.sdate,
                    edate = w.edate,
                    muser = w.muser,
                    mdate = w.mdate,
                    company = w.company,
                    // 优化 formname 计算：先通过 formDict 查找表单名，如果没有找到返回 "Unknown"
                    formname = w.formcode == "ALL"? "ALL": formDict.GetValueOrDefault(w.formcode, "Unknown")
                })
                .ToList();

            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;

            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            int count = auditQuery.Count;

            // 分页数据
            var data = auditQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            result.data = data;
            result.total = count;

            return result;

        }
        public async Task<Result<string>> AddAuditor(AuditorParamsDto request, string userId)
        {
            Result<string> result = new Result<string>();
            Result<bool> check = await InputCheck(request);
            if (!check.data)
            {
                result.status = check.status;
                result.message = check.message;
                return result;
            }
            ApprovalAudit eFormAudit = _ObjectMapper.Map<AuditorParamsDto, ApprovalAudit>(request);
            //判断是否重复
            var repeatQuery = (await _EFormAuditRepository.WithDetailsAsync())
            .Where(w => w.company == eFormAudit.company && w.emplid == eFormAudit.emplid && w.auditid == eFormAudit.auditid && w.formcode == eFormAudit.formcode).ToList();
            if (repeatQuery.Count > 0)
            {
                result.status = 2;
                result.message = L["DataAlreadyexist"];
                return result;
            }
            eFormAudit.cuser = userId;
            eFormAudit.cdate = System.DateTime.Now;
            eFormAudit.muser = userId;
            eFormAudit.mdate = System.DateTime.Now;
            eFormAudit.company = request.company;
            await _EFormAuditRepository.InsertAsync(eFormAudit);
            result.message = L["SaveSuccessMsg"];
            return result;
        }
        public async Task<Result<string>> EditAuditor(AuditorParamsDto request, string userId)
        {
            Result<string> result = new Result<string>();
            Result<bool> check = await InputCheck(request);
            if (!check.data)
            {
                result.status = check.status;
                result.message = check.message;
                return result;
            }
            ApprovalAudit eFormAudit = await _EFormAuditRepository.GetAuditById(request.Id);
            if (eFormAudit == null)
            {
                result.status = 2;
                result.message = L["AuditNotFound"];
                return result;
            }
            eFormAudit.formcode = request.formcode;
            eFormAudit.emplid = request.emplid;
            eFormAudit.Name = request.Name;
            eFormAudit.deptid = request.deptid;
            eFormAudit.auditid = request.auditid;
            eFormAudit.AuditName = request.AuditName;
            eFormAudit.sdate = request.sdate;
            eFormAudit.edate = request.edate;
            eFormAudit.muser = userId;
            eFormAudit.mdate = System.DateTime.Now;
            await _EFormAuditRepository.UpdateAsync(eFormAudit);
            result.message = L["SaveSuccessMsg"];
            return result;
        }
        public async Task<Result<string>> DeleteAuditors(List<Guid?> Ids)
        {
            Result<string> result = new Result<string>();
            List<ApprovalAudit> eFormAudits = (await _EFormAuditRepository.GetAuditsByIds(Ids));
            if (eFormAudits.Count <= 0)
            {
                result.message = L["DeleteFail"] + "：" + L["AuditorNotFound"];
                result.status = 2;
                return result;
            }
            await _EFormAuditRepository.DeleteManyAsync(eFormAudits);
            result.message = L["DeleteSuccess"];
            return result;
        }
        public async Task<Result<bool>> InputCheck(AuditorParamsDto request)
        {
            Result<bool> result = new Result<bool>();
            result.data = true;
            if (string.IsNullOrEmpty(request.emplid))
            {
                result.status = 2;
                result.message = L["EmployeeIDNotEmpty"];
                result.data = false;
                return result;
            }
            if (string.IsNullOrEmpty(request.deptid))
            {
                result.status = 2;
                result.message = L["DepartmentNotEmpty"];
                result.data = false;
                return result;
            }
            if (string.IsNullOrEmpty(request.auditid))
            {
                result.status = 2;
                result.message = L["AuditNotEmpty"];
                result.data = false;
                return result;
            }
            if (string.IsNullOrEmpty(request.sdate.ToString()))
            {
                result.status = 2;
                result.message = L["StartDateNotEmpty"];
                result.data = false;
                return result;
            }
            if (string.IsNullOrEmpty(request.edate.ToString()))
            {
                result.status = 2;
                result.message = L["EndDateNotEmpty"];
                result.data = false;
                return result;
            }
            TimeSpan ts = request.edate - request.sdate;
            if (ts.TotalDays < 0)
            {
                result.status = 2;
                result.data = false;
                result.message = L["EndDateErrorMsg"];
                return result;
            }
            if (!await _EmployeeInfoRepository.EmpIsExist(request.auditid))
            {
                result.status = 2;
                result.data = false;
                result.message = L["AuditidNotExist"] + request.auditid;
                return result;
            }
            if (!await _EmployeeInfoRepository.EmpIsExist(request.emplid))
            {
                result.status = 2;
                result.data = false;
                result.message = L["EmplidNotExist"] + request.emplid;
                return result;
            }
            return result;
        }
        public async Task<Result<List<BDFormDto>>> GetEFormCodeName()
        {
            Result<List<BDFormDto>> result = new();
            var query = (await _bdformRepository.WithDetailsAsync()).ToList();
            var queryResult = _ObjectMapper.Map<List<BDForm>, List<BDFormDto>>(query);
            result.data = queryResult;
            return result;
        }

        public async Task<Result<List<BDFormDto>>> GetEFormCodeNameByArea(string acceptLanguage)
        {
            Result<List<BDFormDto>> result = new();

            if (string.IsNullOrEmpty(acceptLanguage))
            {
                result.status = 2;
                result.message = L["NullAcceptLanguage"];
                return result;
            }

            var query = (await _bdformRepository.WithDetailsAsync()).ToList();
            string languageField = acceptLanguage switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es-MX" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };

            var queryResult = query.Select(item => new BDFormDto
            {
                formcode = item.FormCode,
                formname = GetFormNameByLanguage(item, languageField)
            }).ToList();

            result.data = queryResult;
            return result;
        }

        public async Task<Result<List<BDFormDto>>> GetFormTypeByUser(string acceptLanguage, string userId , bool isSignReport)
        {
            Result<List<BDFormDto>> result = new();

            if (string.IsNullOrEmpty(acceptLanguage))
            {
                acceptLanguage = System.Globalization.CultureInfo.CurrentCulture.Name;
            }

            if (string.IsNullOrEmpty(userId))
            {
                result.data = new List<BDFormDto>();
                return result;
            }

            List<string> userFormcodeList;

            if (isSignReport)
            {
                var signedRnoList = (await _approvalFlowRepository.WithDetailsAsync())
                    .Where(x => !x.isdeleted && (x.aassignedemplid == userId || x.approveremplid == userId))
                    .Select(x => x.rno)
                    .Distinct()
                    .ToList();

                if (!signedRnoList.Any())
                {
                    result.data = new List<BDFormDto>();
                    return result;
                }

                userFormcodeList = (await _cashHeadRepository.GetCashHead(signedRnoList))
                    .Select(x => x.formcode)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
            }
            else
            {
                userFormcodeList = (await _cashHeadRepository.GetUserHead(userId))
                    .Select(x => x.formcode)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
            }

            if (!userFormcodeList.Any())
            {
                result.data = new List<BDFormDto>();
                return result;
            }

            var query = await _bdformRepository.GetByFormcodeList(userFormcodeList);
            string languageField = acceptLanguage switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es-MX" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };

            var queryResult = query.Select(item => new BDFormDto
            {
                formcode = item.FormCode,
                formname = GetFormNameByLanguage(item, languageField)
            }).ToList();

            result.data = queryResult;
            return result;
        }

        // 根據語言取對應的數值
        private string GetFormNameByLanguage(BDForm item, string languageField)
        {
            return languageField switch
            {
                "FormName" => item.FormName,     // 繁體中文
                "FormNameCN" => item.FormNameCN, // 簡體中文
                "FormNameEN" => item.FormNameEN, // 英文
                "FormNameVN" => item.FormNameVN, // 越南語
                "FormNameES" => item.FormNameES, // 西班牙語
                "FormNameCS" => item.FormNameCS, // 捷克語
                _ => item.FormNameEN             // 預設為英文
            };
        }
    }
}
