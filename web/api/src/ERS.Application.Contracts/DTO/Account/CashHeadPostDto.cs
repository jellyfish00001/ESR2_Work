using System;

namespace ERS.DTO.Account
{
    public class CashHeadPostDto
    {
        public Guid Id { get; set; }
        public string FormCode { get; set; }
        public string Rno { get; set; }
        public string CName { get; set; }
        public string DeptId { get; set; }
        public string Ext { get; set; }
        public string Company { get; set; }
        public string ProjectCode { get; set; }
        public string Currency { get; set; }
        public decimal? Amount { get; set; }
        public string PayeeId { get; set; }
        public string PayeeName { get; set; }
        public string PayeeAccount { get; set; }
        public string Welfare { get; set; }
        public string Bank { get; set; }
        public DateTime? Payment { get; set; }
        public string DType { get; set; }
        public decimal? L2L3Seq { get; set; }
        public string StartWith { get; set; }
        public string CompanySAP { get; set; }
        public string Stat { get; set; }
        public string OriginalCurrency { get; set; }
        public string WhetherApprove { get; set; }
        public string ApproveReason { get; set; }
        public string ExpenseType { get; set; }
        public string Vendor { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string ExpenseTypeDesc { get; set; }
        public string VendorDesc { get; set; }
        public string UnifyCode { get; set; }
        public string IsCloudInvoice { get; set; }
        public string IsTemp { get; set; }
        public DateTime? MDate { get; set; }
        public DateTime? CDate { get; set; }
        public string CUser { get; set; }
        public string MUser { get; set; }
        public bool IsDeleted { get; set; }
        public int? OverdueDay { get; set; }
        public string OverdueReason { get; set; }
        public int? OverdueSum { get; set; }
        public string OverdueNo { get; set; }
        public string OverdueStatus { get; set; }
        public decimal? ActualAmount { get; set; }
        public decimal? DeductionAmount { get; set; }
        public decimal? RequestAmount { get; set; }
        public string Status { get; set; }
        public string BusinessTripNo { get; set; }
        public string Program { get; set; }
        public string AdvanceStatus { get; set; }
        public string PaymentWay { get; set; }
        public string Client { get; set; }
    }
}
