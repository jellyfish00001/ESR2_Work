using AutoMapper;
using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArApprover;
using ERS.DTO.ArBankStmt;
using ERS.DTO.ArCashCarryDetail;
using ERS.DTO.ArPayment;
using ERS.DTO.ArBankFubon;
using ERS.DTO.ArSysAccount;
using ERS.DTO.ArSysSdCustomer;
using ERS.DTO.Mailtemplate;
using ERS.DTO.SubSdCustomer;
using ERS.DTO.ArSysPaymentApprovalStep;
using ERS.DTO.Auditor;
using ERS.DTO.BDAccount;
using ERS.DTO.BDAllowedDepartments;
using ERS.DTO.BDCompanyCategory;
using ERS.DTO.BDExp;
using ERS.DTO.BDExpenseDept;
using ERS.DTO.BDExpenseSenario;
using ERS.DTO.BDInvoiceFolder;
using ERS.DTO.BDInvoiceRail;
using ERS.DTO.BDInvoiceType;
using ERS.DTO.BDMealArea;
using ERS.DTO.BDSignlevel;
using ERS.DTO.BDTicketRail;
using ERS.DTO.BDVender;
using ERS.DTO.BDVirtualDepartments;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.Company;
using ERS.DTO.EmpClockevent;
using ERS.DTO.FinApprover;
using ERS.DTO.Invoice;
using ERS.DTO.Payment;
using ERS.DTO.Print;
using ERS.DTO.Proxy;
using ERS.DTO.TransportationCorp;
using ERS.DTO.UberFare;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Bank;
using ERS.Entities.Payment;
using ERS.Entities.Uber;
using ERS.Model;

namespace ERS
{
    public class ERSDomainAutoMapperProfile : Profile
    {
        public ERSDomainAutoMapperProfile()
        {
            CreateMap<ApprovalFlowDto, ApprovalFlow>().ReverseMap();
            CreateMap<CashDetailDto, CashDetail>().ReverseMap();
            // 添加同類型映射配置，用於複製實體
            CreateMap<CashDetail, CashDetail>().ReverseMap();
            CreateMap<CashHeadDto, CashHead>().ReverseMap();
            CreateMap<CashAmountDto, CashAmount>().ReverseMap();
            CreateMap<CashAmount, CashAmountDto>().ReverseMap();
            // 添加同類型映射配置，用於複製實體
            CreateMap<CashAmount, CashAmount>().ReverseMap();
            CreateMap<CashFile, CashFileDto>().ReverseMap();
            CreateMap<QueryPostingDto, Queryposting>().ReverseMap();
            CreateMap<CarryDetailDto, CashCarrydetail>().ReverseMap();
            CreateMap<FinancialApprover, FinReviewDto>().ReverseMap();
            CreateMap<PaymentDetailDto, CashPaymentDetail>().ReverseMap();
            CreateMap<BDExpFormDto, BdExp>().ReverseMap();
            CreateMap<AddBDExpDto, BdExp>().ReverseMap();
            CreateMap<BDExpExcelDto, BdExp>().ReverseMap();
            CreateMap<BDSenarioDto, BDExpenseSenario>().ReverseMap();
            CreateMap<BDSenarioOptionDto, BDExpenseSenario>().ReverseMap();
            CreateMap<ExtraStepsDto, ExtraSteps>().ReverseMap();
            CreateMap<QueryBDAcctDto, BdAccount>().ReverseMap();
            CreateMap<BDAccountParamDto, BdAccount>().ReverseMap();
            CreateMap<QueryBDSignlevelDto, BDSignlevel>().ReverseMap();
            CreateMap<BDSignlevelParamDto, BDSignlevel>().ReverseMap();
            CreateMap<QueryBDExpenseDeptDto, BDExpenseDept>().ReverseMap();
            CreateMap<QueryBDVirtualDepartmentsDto, BDVirtualDept>().ReverseMap();
            CreateMap<QueryBDAllowedDepartmentsDto, BDAllowedDept>().ReverseMap();
            CreateMap<FinancialApprover, FinApproverDto>().ReverseMap();
            CreateMap<BDCompanyCategory, ComInfoDto>().ReverseMap();
            CreateMap<FinancialApprover, FinApproverParamsDto>().ReverseMap();
            CreateMap<FinancialApprover, AddFinApproverDto>().ReverseMap();
            CreateMap<ApprovalAudit, AuditorParamsDto>().ReverseMap();
            CreateMap<BDForm, BDFormDto>().ReverseMap();
            CreateMap<BDInvoiceType, BDInvoiceTypeDto>().ReverseMap();
            CreateMap<BDInvoiceType, AddBDInvTypeDto>().ReverseMap();
            CreateMap<InvTypeCheckDto, EditBDInvTypeDto>().ReverseMap();
            CreateMap<InvTypeCheckDto, AddBDInvTypeDto>().ReverseMap();
            CreateMap<InvoiceTypeDto, BDInvoiceType>().ReverseMap();
            CreateMap<InvoiceDto, Invoice>()
                .ForMember(x => x.abnormalreason, y => { y.MapFrom(z => z.expdesc); })
                .ForMember(x => x.abnormalmsg, y => { y.MapFrom(z => z.expcode); }).ReverseMap();
            CreateMap<Invoice, UpdatePayStatDto>();
            CreateMap<CashHead, PrintDto>();
            CreateMap<SuperCategory, MealCostDto>();
            CreateMap<BDTicketRail, BDTicketRailDto>().ReverseMap();
            CreateMap<BDTicketRail, AddBDTicketRailDto>().ReverseMap();
            CreateMap<BDInvoiceRail, BDInvoiceRailDto>().ReverseMap();
            CreateMap<BDInvoiceRail, AddBDInvoiceRailDto>().ReverseMap();
            CreateMap<BDInvoiceFolder, BDInvoiceFolderDto>()
            .ForMember(x => x.curr, y => { y.MapFrom(z => z.currency); })
            .ReverseMap();
            CreateMap<InvoiceDto, BDInvoiceFolder>()
            .ForMember(w => w.sellername, s => { s.MapFrom(g => g.salesname); })
            .ForMember(w => w.sellertaxid, s => { s.MapFrom(g => g.salestaxno); })
            .ForMember(w => w.buyertaxid, s => { s.MapFrom(g => g.buyertaxno); })
            .ForMember(w => w.untaxamount, s => { s.MapFrom(g => g.amount); })
            .ForMember(w => w.verifytype, s => { s.MapFrom(g => g.verifyStateDesc); })
            .ForMember(w => w.invtypename, s => { s.MapFrom(g => g.invdesc); })
            .ForMember(w => w.currency, s => { s.MapFrom(g => g.curr); })
            .ForMember(w => w.abnormalreason, s => { s.MapFrom(g => g.expdesc); })
            .AfterMap((src, dest) =>
            {
                dest.paytype = src.paymentStatDesc;
            })
            .ReverseMap();
            CreateMap<BDInvoiceFolder, UnpaidInvInfoDto>()
            .ForMember(w => w.collectionName, s => { s.MapFrom(g => g.sellername); })
            .ForMember(w => w.collectionNo, s => { s.MapFrom(g => g.sellertaxid); })
            .ForMember(w => w.paymentNo, s => { s.MapFrom(g => g.buyertaxid); })
            .ForMember(w => w.paymentName, s => { s.MapFrom(g => g.buyername); })
            .ForMember(w => w.oamount, s => { s.MapFrom(g => g.amount); })
            .ForMember(w => w.amount, s => { s.MapFrom(g => g.untaxamount); })
            .ForMember(w => w.verifyStateDesc, s => { s.MapFrom(g => g.verifytype); })
            .ForMember(w => w.invdesc, s => { s.MapFrom(g => g.invtypename); })
            .ForMember(w => w.curr, s => { s.MapFrom(g => g.currency); })
            .ForMember(w => w.expdesc, s => { s.MapFrom(g => g.abnormalreason); })
            .ForMember(w => w.invtype, s => { s.MapFrom(g => g.invtypename); })
            .AfterMap((src, dest) =>
            {
                dest.invstat = src.verifytype == "Lock" ? "Lock" : "N";
                dest.paymentStatDesc = src.paytype;
            })
            .ReverseMap();
            CreateMap<SignForm, SignlogDto>()
                .ForMember(x => x.rno, y => { y.MapFrom(z => z.formno); })
                .ForMember(x => x.astepname, y => { y.MapFrom(z => z.step); })
                .ForMember(x => x.aemplid, y => { y.MapFrom(z => z.signer_emplid); })
                .ForMember(x => x.aname, y => { y.MapFrom(z => z.signer_cname); })
                .ForMember(x => x.aename, y => { y.MapFrom(z => z.signer_ename); })
                .ForMember(x => x.adate, y => { y.MapFrom(z => z.sign_date); })
                .ForMember(x => x.aresult, y => { y.MapFrom(z => z.sign_result); })
                .ForMember(x => x.aremark, y => { y.MapFrom(z => z.sign_remark); })
                .ForMember(x => x.step, y => { y.MapFrom(z => z.seq); })
                .AfterMap((src, dest) =>
                {
                })
                ;
            CreateMap<SignForm, AlistDto>()
                .ForMember(x => x.rno, y => { y.MapFrom(z => z.formno); })
                .ForMember(x => x.stepname, y => { y.MapFrom(z => z.step); })
                .ForMember(x => x.cemplid, y => { y.MapFrom(z => z.signer_emplid); })
                .ForMember(x => x.deptid, y => { y.MapFrom(z => z.signer_deptid); })
                .ForMember(x => x.adate, y => { y.MapFrom(z => z.sign_date); })
                .ForMember(x => x.formcode, y => { y.MapFrom(z => z.form_code); })
                .ForMember(x => x.step, y => { y.MapFrom(z => z.seq); })
                .AfterMap((src, dest) =>
                {
                    dest.approval = src.signer_emplid + "/" + src.signer_ename;
                    dest.status = src.status == "Finish" ? "F" : "P";
                })
            ;
            CreateMap<CashCarrydetail, CarryDetailReportDto>()
            .AfterMap((src, dest) =>
            {
                dest.postdate = src.postdate.HasValue ? src.postdate.Value.ToString("yyyyMMdd") : null;
                dest.docdate = src.docdate.HasValue ? src.docdate.Value.ToString("yyyyMMdd") : null;
                dest.baslindate = src.BasLinDate.HasValue ? src.BasLinDate.Value.ToString("yyyyMMdd") : null;
            })
            .ReverseMap();
            CreateMap<ProxyCash, ProxyCashDto>().ReverseMap();
            CreateMap<ApprovalProxy, ProxyDto>().ReverseMap();
            CreateMap<EmployeeInfo, ProxyPeopleDto>();
            CreateMap<BDMealArea, AddBDMealAreaDto>().ReverseMap();
            CreateMap<CashCarrydetail, SACarryDetailReportDto>().AfterMap((src, dest) =>
            {
                dest.postdate = src.postdate.HasValue ? src.postdate.Value.ToString("yyyyMMdd") : null;
                dest.docdate = src.docdate.HasValue ? src.docdate.Value.ToString("yyyyMMdd") : null;
            })
            .ReverseMap();

            CreateMap<UpdatePayStatDto, ERSInvDto>()
            .ForMember(w => w.Invcode, y => { y.MapFrom(z => z.invcode); })
            .ForMember(w => w.Invno, y => { y.MapFrom(z => z.invno); });

            CreateMap<Invoice, ERSInvDto>()
            .ForMember(w => w.Invcode, y => { y.MapFrom(z => z.invcode); })
            .ForMember(w => w.Invno, y => { y.MapFrom(z => z.invno); });

            CreateMap<BDCompanyCategory, BDCompanyCategoryParamDto>().ReverseMap();
            CreateMap<BDCompanyCategoryParamDto, BDCompanyCategory>().ReverseMap();
            CreateMap<BDVender, BDVenderParamDto>().ReverseMap();
            CreateMap<BDCompanySite, BDCompanySiteParamDto>().ReverseMap();
            CreateMap<CashUberHead, CashUberHeadDto>().ReverseMap();
            CreateMap<CashUberDetail, CashUberDetailDto>().ReverseMap();
            CreateMap<CashCarrydetail, CashCarryDetailDto>().ReverseMap();

            // 入賬明細
            CreateMap<CashCarryDetailDto, CashCarrydetail>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CarryNo, opt => opt.Ignore())
                .ForMember(dest => dest.company, opt => opt.Ignore())
                .ForMember(dest => dest.CarryItem, opt => opt.Ignore())
                .ForMember(dest => dest.item, opt => opt.Ignore())
                .ForMember(dest => dest.rno, opt => opt.Ignore())
                .ForMember(dest => dest.cdate, opt => opt.Ignore())
                .ForMember(dest => dest.cuser, opt => opt.Ignore())
                .ForMember(dest => dest.mdate, opt => opt.Ignore())
                .ForMember(dest => dest.muser, opt => opt.Ignore())
                .ForMember(dest => dest.formcode, opt => opt.Ignore())
                .ForMember(dest => dest.AcctCode, opt => opt.Ignore())
                .ForMember(dest => dest.CashCarryHeadID, opt => opt.Ignore())
                .ForMember(dest => dest.historyUpdate, opt => opt.Ignore());

            CreateMap<CashCarryhead, CarryHeadReportDto>();

            CreateMap<CashPaymentHead, CashPaymentHeadDto>().ReverseMap();
            CreateMap<ExpenseSenarioExtraSteps, ExpenseSenarioExtraStepsDto>().ReverseMap();
            CreateMap<CashCarryhead, CashCarryDto>().ReverseMap();
            CreateMap<TransportationCorp, TransportationCorpDto>().ReverseMap();
            CreateMap<BDBusLine, BDBuslineDto>().ReverseMap();

            CreateMap<AuthUserCompanyDTO, AuthUserCompany>().ReverseMap();
            CreateMap<AuthUserCompany, AuthUserCompanyDTO>().ReverseMap();
            CreateMap<EmpClockeventDto, EmpClockevent>().ReverseMap();
            CreateMap<EmpClockevent, EmpClockeventDto>().ReverseMap();
            CreateMap<UberMonthRaw, UberMonthResultDto>().ReverseMap();
            CreateMap<UberMonthResultDto, UberMonthRaw>().ReverseMap();
            CreateMap<UberMonthlyStatus, UberMonthlyStatusDto>().ReverseMap();
            CreateMap<UberMonthlyStatus, UberMonthlyStatus>().ReverseMap();
            CreateMap<UberMonthlyStatusDto, UberMonthlyStatus>().ReverseMap();
            CreateMap<UberMonthlyStatusDetail, UberMonthlyStatusDetailDto>().ReverseMap();
            CreateMap<UberMonthlyStatusDetail, UberMonthlyStatusDetail>().ReverseMap();
            CreateMap<UberMonthlyStatusDetailDto, UberMonthlyStatusDetail>().ReverseMap();
            CreateMap<ArSysAccount, QueryArSysAccountDto>().ReverseMap();
            CreateMap<QueryArSysAccountDto, ArSysAccount>().ReverseMap();
            CreateMap<ArSysAccount, ArSysAccount>().ReverseMap();
            CreateMap<ArSysAccountParamDto, ArSysAccount>().ReverseMap();
            CreateMap<ArBankStmtQrQueryDto, ArBankStmtQr>().ReverseMap();
            CreateMap<ArBankStmtQr, ArBankStmtQrQueryDto>().ReverseMap();
            CreateMap<ArBankStmtIcbcQueryDto, ArBankStmtIcbc>().ReverseMap();
            CreateMap<ArBankStmtIcbc, ArBankStmtIcbcQueryDto>().ReverseMap();
            CreateMap<ArBankStmtCcbQueryDto, ArBankStmtCcb>().ReverseMap();
            CreateMap<ArBankStmtCcb, ArBankStmtCcbQueryDto>().ReverseMap();
            CreateMap<ArBankStmtUnifiedQueryDto, ArBankStmtUnified>().ReverseMap();
            CreateMap<ArBankStmtUnified, ArBankStmtUnifiedQueryDto>().ReverseMap();
            CreateMap<ArSysPaymentApprovalStep, ArSysPaymentApprovalStepDto>().ReverseMap();
            CreateMap<ArApprovalFlow, ArApprovalFlowDto>().ReverseMap();
            CreateMap<ArCashCarryhead, ArCashCarryheadDto>().ReverseMap();
            CreateMap<ArCashCarrydetail, ArCashCarrydetailDto>().ReverseMap();
            CreateMap<ArPaymentHead, ArPaymentHeadDto>().ReverseMap();
            CreateMap<ArPaymentHeadDto, ArPaymentHead>().ReverseMap();
            CreateMap<ArPaymentHead, ArPaymentHead>().ReverseMap();
            CreateMap<ArPaymentDetail, ArPaymentDetailDto>().ReverseMap();
            CreateMap<ArPaymentDetailDto, ArPaymentDetail>();
            CreateMap<ArPaymentDetail, ArPaymentDetail>().ReverseMap();
            CreateMap<ArPaymentFile, ArPaymentFileDto>().ReverseMap();
            CreateMap<ArPaymentFileDto, ArPaymentFile>().ReverseMap();
            CreateMap<ArPaymentFile, ArPaymentFile>().ReverseMap();
            CreateMap<ArPaymentProject, ArPaymentProjectDto>().ReverseMap();
            CreateMap<ArPaymentReceipt, ArPaymentReceiptDto>().ReverseMap();
            CreateMap<ArSysSdCustomer, ArSysSdCustomerDto>().ReverseMap();
            CreateMap<SubSdCustomer, SubSdCustomerDto>().ReverseMap();
            CreateMap<ArBankFubon, ArBankFubonDto>().ReverseMap();
            CreateMap<Mailtemplate, MailtemplateDto>().ReverseMap();
            CreateMap<ArApprover, ArApproverParamDto>().ReverseMap();
            CreateMap<ArApproverParamDto, ArApprover>().ReverseMap();
        }
    }
}
