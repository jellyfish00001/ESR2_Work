using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.Entities;
using System.Collections.Generic;

namespace ERS.Model.Print
{
    /// <summary>
    /// 各表單列印重複資料
    /// </summary>
    public class PrintCommonDataModel
    {
        /// <summary>
        /// 單據
        /// </summary>
        public CashHeadDto HeadDto { get; set; }
        /// <summary>
        /// 明細
        /// </summary>
        public List<CashDetailDto> DetailDtos { get; set; } = new();
        /// <summary>
        /// 第一筆明細
        /// </summary>
        public CashDetailDto FirstDetailDto { get; set; }
        /// <summary>
        /// 總金額
        /// </summary>
        public CashAmountDto AmountDto { get; set; }
        /// <summary>
        /// 明細 Entity（特殊欄位補值用）
        /// </summary>
        public List<CashDetail> DetailEntities { get; set; } = new();
        /// <summary>
        /// 發票夾
        /// </summary>
        public List<BDInvoiceFolder> InvoiceFolders { get; set; } = new();
        /// <summary>
        /// 明細發票
        /// </summary>
        public List<Invoice> Invoices { get; set; } = new();
        /// <summary>
        /// 簽核流程
        /// </summary>
        public Result<List<ApprovalFlowDto>> SignLogs { get; set; } = new() { data = new List<ApprovalFlowDto>() };
        /// <summary>
        /// 員工基本資料（電話篩選）
        /// </summary>
        public List<EmployeeInfo> EmployeeInfos { get; set; } = new();
        /// <summary>
        /// 申請人電話
        /// </summary>
        public string ApplicantPhone { get; set; } = string.Empty;
    }
}
