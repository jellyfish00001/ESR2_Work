using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.PapreSign;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static ERS.DomainServices.ApprovalFlowDomainService;
namespace ERS.DomainServices
{
    public class ApprovalPaperDomainService : CommonDomainService, IApprovalPaperDomainService
    {
        private IApprovalPaperRepository _ApprovalPaperRepository;
        private IBDFormRepository _BDformRepository;
        private ICashFileRepository _cashfileRepository;
        private IMinioRepository _MinioRepository;
        private IObjectMapper _objectMapper;
        private IRepository<BDPaperSign, Guid> _BDPaperSignRepository;
        private ICashHeadRepository _CashHeadRepository;
        private IAccountDomainService _AccountDomainService;
        private IMinioDomainService _minioDomainService;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IRepository<ApprovalFlow, Guid> _approvalflowRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private readonly Common.EmailHelper _EmailHelper;
        private IAppConfigRepository _AppConfigRepository;

        public ApprovalPaperDomainService(
            IApprovalPaperRepository ApprovalPaperRepository,
            IApprovalFlowRepository iApprovalFlowRepository,
            ICashFileRepository cashfileRepository,
            IBDFormRepository BDformRepository,
            IMinioRepository MinioRepository,
            IRepository<BDPaperSign, Guid> BDPaperSignRepository,
            ICashHeadRepository CashHeadRepository,
            IAccountDomainService AccountDomainService,
            IObjectMapper ObjectMapper,
            IEmployeeInfoRepository EmployeeInfoRepository,
            IApprovalFlowRepository approvalFlowRepository,
            IMinioDomainService minioDomainService,
            Common.EmailHelper emailHelper,
            IAppConfigRepository appConfigRepository,
            IEmpOrgRepository empOrgRepository)
        {
            _ApprovalPaperRepository = ApprovalPaperRepository;
            _BDformRepository = BDformRepository;
            _cashfileRepository = cashfileRepository;
            _MinioRepository = MinioRepository;
            _BDPaperSignRepository = BDPaperSignRepository;
            _AccountDomainService = AccountDomainService;
            _objectMapper = ObjectMapper;
            _minioDomainService = minioDomainService;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _ApprovalFlowRepository = iApprovalFlowRepository;
            _CashHeadRepository = CashHeadRepository;
            _EmailHelper = emailHelper;
            _EmpOrgRepository = empOrgRepository;
            _AppConfigRepository = appConfigRepository;
        }
        // 按签核人工号分页查询待签核的纸本单（含发票）
        public async Task<Result<List<PaperDto>>> QueryUnsignPaperByemplid(Request<PaperQueryDto> request)
        {
            Result<List<PaperDto>> result = new Result<List<PaperDto>>();
            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            //  取出待签核paper
            var resultQuery1 = from pq in (await _ApprovalPaperRepository.WithDetailsAsync())
                               join head in (await _CashHeadRepository.WithDetailsAsync())
                                        on pq.rno equals head.rno into headGroup
                               from head in headGroup.DefaultIfEmpty()
                               join bdForm in (await _BDformRepository.WithDetailsAsync())
                                   on head.formcode equals bdForm.FormCode into formGroup
                               from bdForm in formGroup.DefaultIfEmpty()
                               where pq.emplid == request.data.emplid && pq.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                               select new
                               {
                                   rno = pq.rno,
                                   formcode = head != null ? head.formcode : null,
                                   cuser = head != null ? head.cuser : null,
                                   cname = head != null ? head.cname : null,
                                   cdate = head != null ? head.cdate : null,
                                   apid = bdForm.SignMenuKey,
                                   formname = bdForm.FormName,
                                   payment = head != null ? head.payment : null,
                                   status = head != null ? head.status : null,
                               };
            if (!resultQuery1.Any())
            {
                return new Result<List<PaperDto>>()
                {
                    status = 1,
                    message = L["NoData"],
                    data = new List<PaperDto>()
                };
            }
            result.total = await resultQuery1.CountAsync();

            if (result.total == 0)
            {
                return result;
            }
            // 分页查询
            var pagedQuery = await resultQuery1
                .OrderByDescending(x => x.cdate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 获取 cashdetail 中的 deptid 数据
            var rnoList = pagedQuery.Select(q => q.rno).Distinct().ToList();

            // 获取待签核步骤的 stepname
            var approvalflowData = (await _ApprovalFlowRepository.WithDetailsAsync())
                .AsQueryable()
                .Where(w => rnoList.Contains(w.rno) && w.status == ERSConsts.FormStatus.PendingApproval.ToValue()) // 筛选待签核状态
                .Select(w => new { w.rno, w.step, w.stepname })
                .ToList();

            // 创建 rno -> 去重后的 stepname 字典
            var approvalFlowDict = approvalflowData
                .GroupBy(w => w.rno)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(",", g.Select(x => x.stepname).Distinct()) // 去重并用逗号拼接
                );

            List<CashFile> filequery = new List<CashFile>();
            List<CashFileDto> filedata = new List<CashFileDto>();
            List<CashFileDto> invlist = new List<CashFileDto>();
            foreach (var item in resultQuery1)
            {
                // 取发票清单
                filequery = (await _cashfileRepository.GetByNo(item.rno)).ToList();
                filedata = _objectMapper.Map<List<CashFile>, List<CashFileDto>>(filequery);
                string area = await _minioDomainService.GetMinioArea(item.cuser);
                foreach (var file in filedata)
                {
                    file.url = !String.IsNullOrEmpty(file.path) ? await _MinioRepository.PresignedGetObjectAsync(file.path, area) : String.Empty;
                }
                invlist.AddRange(filedata);
            }
            result.data = pagedQuery.Select(q =>
           {
               string stepname = approvalFlowDict.GetValueOrDefault(q.rno);

               return new PaperDto
               {
                   rno = q.rno,
                   formcode = q.formcode,
                   formname = q.formname,
                   cemplid = q.cuser,
                   cname = q.cname,
                   cdate = q.cdate,
                   stepname = q.status == ERSConsts.FormStatus.PendingApproval.ToValue() ? stepname : q.status,
                   apid = q.apid,
                   payment = q.payment,
                   invlist = invlist.Where(x => x.rno == q.rno).OrderBy(i => i.item).ToList()
               };
           }).ToList();
            return result;
        }
        // 签核api（纸本单据中签核）
        public async Task<Result<string>> SignPaper(List<string> rno, string emplid)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            foreach (var item in rno)
            {
                ApprovalPaper approvePaper = await queryPaper(item);
                if (approvePaper != null)
                {
                    if (approvePaper.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    {
                        if (approvePaper.emplid == emplid)
                        {
                            approvePaper.status = ERSConsts.FormStatus.Approved.ToValue();
                            approvePaper.aemplid = emplid;
                            await _ApprovalPaperRepository.UpdateAsync(approvePaper);
                        }
                        else
                        {
                            result.message = item + "" + L["notTheCurrentSigner"];
                            return result;
                        }
                    }
                    else
                    {
                        result.message = item + "" + L["nonSignoff"];
                        return result;
                    }
                }
                else
                {
                    result.message = item + "" + L["docNotFound"];
                    return result;
                }
            }
            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }
        // 签核api(报销单中签核)
        public async Task<Result<string>> SignPaper(List<string> rno, string emplid, bool isFinance = false)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            foreach (var item in rno)
            {
                ApprovalPaper approvalPaper = await queryPaper(item);
                if (approvalPaper != null)
                {
                    if (approvalPaper.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    {
                        if (approvalPaper.emplid == emplid || isFinance)
                        {
                            approvalPaper.status = ERSConsts.FormStatus.Approved.ToValue();
                            approvalPaper.aemplid = emplid;
                            approvalPaper.aemplid_name = _EmployeeInfoRepository.QueryByEmplidOrEngName(emplid).Result.FirstOrDefault().name_a;  //簽核人姓名
                            await _ApprovalPaperRepository.UpdateAsync(approvalPaper);
                        }
                        else
                        {
                            result.message = item + "" + L["notTheCurrentSigner"];
                            return result;
                        }
                    }
                    else
                    {
                        result.message = item + "" + L["nonSignoff"];
                        return result;
                    }
                }
                else
                {
                    result.message = item + "" + L["docNotFound"];
                    return result;
                }
            }
            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }
        /// <summary>
        /// 為需要繳交紙本的單據，建立或更新紙本簽核追蹤記錄
        /// </summary>
        /// <param name="rno">報銷單號</param>
        /// <param name="formcode">表單代碼</param>
        /// <param name="user">申請人</param>
        /// <param name="company">公司別</param>
        public async Task<Result<string>> addPaper(string rno, string formcode, string user, string company)
        {
            Result<string> result = new Result<string>();
            // 檢查是否已存在此單號的紙本追蹤記錄
            ApprovalPaper approvalPaper = await queryPaper(rno);
            if (approvalPaper != null)
            {
                approvalPaper.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                approvalPaper.muser = user;
                approvalPaper.mdate = System.DateTime.Now;
                await _ApprovalPaperRepository.UpdateAsync(approvalPaper);
                return result;
            }
            // 申請人資料
            EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(user);
            // 找對應的紙本文件接收人
            BDPaperSign bDPaperSign = (await _BDPaperSignRepository.WithDetailsAsync()).Where(b => b.company == company && b.plant == employee.plant).FirstOrDefault();
            if (bDPaperSign == null)
                bDPaperSign = (await _BDPaperSignRepository.WithDetailsAsync()).Where(b => b.company == company && b.plant == "OTHERS").FirstOrDefault();
            //找不到廠區接收人，找公司通用預設接收人
            if (bDPaperSign != null)
            {
                ApprovalPaper paper = new ApprovalPaper();
                paper.rno = rno;
                paper.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                paper.aemplid = "";
                paper.formcode = formcode;
                paper.emplid = bDPaperSign.emplid;
                if (paper.emplid != null)
                {
                    paper.emplid_name = _EmployeeInfoRepository.QueryByEmplidOrEngName(paper.emplid).Result.FirstOrDefault().name_a;  //簽核人姓名
                }
                paper.company = company;
                paper.cuser = user;
                paper.cdate = System.DateTime.Now;
                await _ApprovalPaperRepository.InsertAsync(paper);
                return result;
            }
            result.status = 2;
            result.message = rno;
            return result;
        }
        public async Task<Result<string>> RejectPaper(string rno, string user)
        {
            Result<string> result = new Result<string>();
            ApprovalPaper approvalPaper = await queryPaper(rno);
            if (approvalPaper != null)
            {
                approvalPaper.status = ERSConsts.FormStatus.Rejected.ToValue();
                await _ApprovalPaperRepository.UpdateAsync(approvalPaper);
            }
            return result;
        }
        public async Task<ApprovalPaper> queryPaper(string rno)
        {
            return (await _ApprovalPaperRepository.WithDetailsAsync()).Where(b => b.rno == rno).FirstOrDefault();
        }

        public async Task<Result<string>> addPaperNew(CashHead list)
        {
            Result<string> result = new Result<string>();
            // 檢查是否已存在此單號的紙本追蹤記錄
            ApprovalPaper approvalPaper = await queryPaper(list.rno);
            try
            {
                if (approvalPaper != null)
                {
                    await _ApprovalPaperRepository.DeleteAsync(approvalPaper);
                }
                List<CashDetail> details = list.CashDetailList.ToList();
                var newDetails = details.SelectMany(detail =>
                {
                    // 检查 deptid 是否为 JSON 格式
                    var deptInfo = detail.deptid.StartsWith("[") && detail.deptid.EndsWith("]")
                        ? JsonConvert.DeserializeObject<List<departCost>>(detail.deptid)
                        : null;

                    if (deptInfo != null)
                    {
                        // JSON 格式的情况：生成多个 CashDetailDto
                        return deptInfo.Select(item => new CashDetailDto()
                        {
                            formcode = detail.formcode,
                            deptid = item.deptId,
                            flag = detail.flag,
                            amount = item.amount,
                            baseamt = item.baseamount,
                            senarioid = detail.senarioid,
                            Id = Guid.NewGuid()
                        });
                    }
                    else
                    {
                        // 非 JSON 格式，直接映射
                        return new[] { _objectMapper.Map<CashDetail, CashDetailDto>(detail) };
                    }
                }).ToList();
                List<SignDept> signDept = newDetails
                    .GroupBy(d => d.deptid)
                    .Select(g => new SignDept
                    {
                        deptid = g.Key,
                        amount = g.Sum(d =>
                            d.formcode == "CASH_5"
                                ? d.amount1 ?? 0 // 如果 formcode 是 "CASH_5"，加總 amount1 欄位
                                : (d.formcode == "CASH_2" && d.flag != 0 ? d.amount ?? 0 : d.baseamt ?? 0)), // 保留原邏輯
                    }).ToList();
                SignDept maxAmountDept = signDept.OrderByDescending(a => a.amount).FirstOrDefault();
                // 最大金額 部門 plant
                string deptPlant = (await _EmpOrgRepository.WithDetailsAsync())
                       .Where(o => o.deptid == maxAmountDept.deptid)
                       .Select(o => o.plant_id_a)
                       .FirstOrDefault();
                // 找對應的紙本文件接收人
                BDPaperSign bDPaperSign = (await _BDPaperSignRepository.WithDetailsAsync()).Where(b => b.company == list.company && b.plant.ToUpper() == deptPlant.ToUpper()).FirstOrDefault();
                if (bDPaperSign == null)
                    bDPaperSign = (await _BDPaperSignRepository.WithDetailsAsync()).Where(b => b.company == list.company && b.plant.ToUpper() == "ALL").FirstOrDefault();
                //找不到廠區接收人，找公司通用預設接收人
                if (bDPaperSign != null)
                {
                    ApprovalPaper paper = new ApprovalPaper();
                    paper.rno = list.rno;
                    paper.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                    paper.aemplid = "";
                    paper.formcode = list.formcode;
                    paper.emplid = bDPaperSign.emplid;
                    if (paper.emplid != null)
                    {
                        paper.emplid_name = _EmployeeInfoRepository.QueryByEmplidOrEngName(paper.emplid).Result.FirstOrDefault().name_a;  //簽核人姓名
                    }
                    paper.company = list.company;
                    paper.cuser = list.cuser;
                    paper.cdate = System.DateTime.Now;
                    await _ApprovalPaperRepository.InsertAsync(paper);
                    return result;
                }
            }
            catch (Exception ex)
            {

                var replaceEmployees = await _AppConfigRepository.GetReplaceMailBySite("IT");
                if (replaceEmployees != null || replaceEmployees.Count > 0)
                {

                    var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));

                    _EmailHelper.SendEmail("ESP2.0: 生成纸本签核异常：", string.Join(";", validEmails) ?? "wiwi_wei@wistron.com",
                        "wiwi_wei@wistron.com",
                        $"單號: {list.rno} userId: {list.cuser} 錯誤訊息: {ex.Message} ");
                }
            }
            result.status = 2;
            result.message = list.rno;
            return result;
        }
    }
}

