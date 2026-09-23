using AutoMapper;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.Application.Contracts.DTO.Report;
using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.DTO.ArSysBarcode;
using ERS.DTO.PubAirflowBarcode;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArCashCarryDetail;
using ERS.DTO.ArApprover;
using ERS.DTO.ArPayment;
using ERS.DTO.ArSysPaymentApprovalStep;
using ERS.DTO.ArSysPaymentItem;
using ERS.DTO.ArSysPaymentMethod;
using ERS.DTO.ArSysSdCustomer;
using ERS.DTO.Mailtemplate;
using ERS.DTO.ArSysPaymentType;
using ERS.DTO.ArBankFubon;
using ERS.Entities.Approval;
using ERS.DTO.SubSdCustomer;
using ERS.DTO.Application;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.BDCash;
using ERS.DTO.BDContactWindow;
using ERS.DTO.BDExpenseSenario;
using ERS.DTO.BDPaperSign;
using ERS.DTO.BDTreelevel;
using ERS.DTO.DataDictionary;
using ERS.DTO.UberFare;
using ERS.Entities;
using ERS.Entities.Bank;
using ERS.Entities.Uber;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ERS;

/// <summary>
/// 主要目的是通过 AutoMapper 配置对象映射规则，简化 DTO 和实体之间的转换逻辑，提升代码的可维护性和开发效率。
/// 它是应用层中处理对象映射的重要工具
/// </summary>
public class ERSApplicationAutoMapperProfile : Profile
{
    public ERSApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<AppConfig, AppConfigDto>().ReverseMap();
        CreateMap<ERS.Common.Result<IList<string>>, Result<IList<string>>>().ReverseMap();
        CreateMap<CreateUpdateAppConfigDto, AppConfig>();
        CreateMap<CashHeadDto, CashHead>().ReverseMap();
        CreateMap<CashDetailDto, CashDetail>()
            .AfterMap((src, dest) => { dest.deptid = src.deptList != null && src.deptList.Count > 0 ? JsonConvert.SerializeObject(src.deptList) : src.deptid; });

        CreateMap<CashDetail, CashDetailDto>()
            .ForMember(d => d.origin, o => o.MapFrom(s => s.Origin))
            .ForMember(d => d.destination, o => o.MapFrom(s => s.Destination))
            .ForMember(d => d.billNoAndSummary, o => o.MapFrom(s => s.billNoAndSummary))
            .AfterMap((src, dest) =>
            {
                dest.deptList = !string.IsNullOrEmpty(src.deptid) && src.deptid.StartsWith("[") && src.deptid.EndsWith("]")
                    ? JsonConvert.DeserializeObject<List<departCost>>(src.deptid)
                    : null;
            });

        CreateMap<CashFileDto, CashFile>().ReverseMap();
        CreateMap<CashAmountDto, CashAmount>().ReverseMap()
            .ForMember(x => x.taxloss, y => { y.MapFrom(z => z.tax_loss); });
        CreateMap<InvoiceDto, Invoice>()
            .ForMember(x => x.abnormalreason, y => { y.MapFrom(z => z.expdesc); })
            .ForMember(x => x.abnormalmsg, y => { y.MapFrom(z => z.expcode); }).ReverseMap();
        CreateMap<ReportDto, CashHead>();
        CreateMap<ReportDto, CashDetail>();
        CreateMap<ReportDto, CashAmount>();
        CreateMap<BDCashDto, BDCashReturn>().ReverseMap();
        CreateMap<EmporgDto, EmpOrg>().ReverseMap();
        CreateMap<FinancialApprover, FinReviewDto>().ReverseMap();
        CreateMap<BDPaperSign, AddPaperSignDto>().ReverseMap();
        CreateMap<BDPaperSign, EditPaperSignDto>().ReverseMap().ForMember(w => w.Id, opt => opt.Ignore());
        CreateMap<BDPaperSign, PaperSignDto>().ReverseMap();
        CreateMap<NickNameCommonDto, CustomerNickname>().ReverseMap();
        CreateMap<HelpManualDto, HelpManual>().ReverseMap();
        CreateMap<BDTreelevel, QueryBDTreelevelDto>()
            .ForMember(w => w.levelname, s => { s.MapFrom(g => g.levelname); })
            .ForMember(w => w.leveltwname, s => { s.MapFrom(g => g.leveltwname); })
            .ForMember(w => w.levelcnname, s => { s.MapFrom(g => g.levelcnname); })
            .ForMember(w => w.levelnum, s => { s.MapFrom(g => g.levelnum); });

        // 添加 DataDictionary 到 QueryDataDictionaryDto 的映射
        CreateMap<DataDictionary, QueryDataDictionaryDto>().ReverseMap();

        CreateMap<BDContactWindow, ContactWindowDto>().ReverseMap();
        CreateMap<BDContactWindow, ProxyPeopleDto>().ReverseMap();
        CreateMap<ExpenseSenarioExtraSteps, ExpenseSenarioExtraStepsDto>()
        .ForMember(w => w.ApproverEmplid, s => { s.MapFrom(g => g.approver_emplid); })
        .ForMember(w => w.Position, s => { s.MapFrom(g => g.position); })
                .ForMember(w => w.Name, s => { s.MapFrom(g => g.name); })
                                                .ForMember(w => w.ExpCode, s => { s.MapFrom(g => g.exp_code); })
                                .ForMember(w => w.BdexpId, s => { s.MapFrom(g => g.bdexp_id); })
        .ForMember(w => w.ApproverNameA, s => { s.MapFrom(g => g.approver_name_a); })
        .ForMember(w => w.ApproverName, s => { s.MapFrom(g => g.approver_name); })
        .ForMember(w => w.Order, s => { s.MapFrom(g => g.order); });
        CreateMap<UberTransactionalDayDto, UberTransactionalDay>().ReverseMap();
        CreateMap<UberTransactionalDay, UberTransactionalDayDto>().ReverseMap();
        CreateMap<BDTaxCategory, BDTaxCategoryDto>().ReverseMap();
        CreateMap<ArSysBarcode, ArSysBarcodeDto>().ReverseMap();
        CreateMap<PubAirflowBarcode, PubAirflowBarcodeDto>().ReverseMap();
        CreateMap<ArSysPaymentType, ArSysPaymentTypeDto>().ReverseMap();
        CreateMap<ArSysPaymentItem, ArSysPaymentItemDto>().ReverseMap();
        CreateMap<ArSysPaymentMethod, ArSysPaymentMethodDto>().ReverseMap();
        CreateMap<ArSysSdCustomer, ArSysSdCustomerDto>().ReverseMap();
        CreateMap<ArApprover, ArApproverDto>().ReverseMap();
        CreateMap<ArPaymentHead, ArPaymentHeadDto>().ReverseMap();
        CreateMap<ArPaymentDetail, ArPaymentDetailDto>().ReverseMap();
        CreateMap<ArPaymentFile, ArPaymentFileDto>().ReverseMap();
        CreateMap<ArPaymentProject, ArPaymentProjectDto>().ReverseMap();
        CreateMap<ArPaymentReceipt, ArPaymentReceiptDto>().ReverseMap();
        CreateMap<SubSdCustomer, SubSdCustomerDto>().ReverseMap();
        CreateMap<ArBankFubon, ArBankFubonDto>().ReverseMap();
        CreateMap<Mailtemplate, MailtemplateDto>().ReverseMap();
        CreateMap<ArSysPaymentApprovalStep, ArSysPaymentApprovalStepDto>().ReverseMap();
        CreateMap<ArApprovalFlow, ArApprovalFlowDto>().ReverseMap();
        CreateMap<ArCashCarryhead, ArCashCarryheadDto>().ReverseMap();
        CreateMap<ArCashCarrydetail, ArCashCarrydetailDto>().ReverseMap();
    }
}
