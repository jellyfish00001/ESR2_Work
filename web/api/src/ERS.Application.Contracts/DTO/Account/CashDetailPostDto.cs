using ERS.DTO.Application;
using System;
using System.Collections.Generic;

namespace ERS.DTO.Account
{
    public class CashDetailPostDto
    {
        public Guid Id { get; set; }
        public string FormCode { get; set; }
        public string Rno { get; set; }
        public int Seq { get; set; }
        public DateTime Rdate { get; set; }
        public string Currency { get; set; }
        public decimal Amount1 { get; set; }
        public string DeptId { get; set; }
        public string Summary { get; set; }
        public string Object { get; set; }
        public string Keep { get; set; }
        public string Remarks { get; set; }
        public decimal Amount2 { get; set; }
        public string BaseCurr { get; set; }
        public decimal BaseAmt { get; set; }
        public decimal Rate { get; set; }
        public string ExpCode { get; set; }
        public string ExpName { get; set; }
        public string AcctCode { get; set; }
        public string AcctName { get; set; }
        public DateTime? RevsDate { get; set; }
        public string PayTyp { get; set; }
        public string PayName { get; set; }
        public string PayeeId { get; set; }
        public string PayeeName { get; set; }
        public string PayeeAccount { get; set; }
        public string Bank { get; set; }
        public string Stat { get; set; }
        public string PayeeDeptId { get; set; }
        public decimal AdvanceAmount { get; set; }
        public string AdvanceCurrency { get; set; }
        public decimal AdvanceBaseAmount { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceCode { get; set; }
        public string TaxCode { get; set; }
        public decimal PreTaxAmount { get; set; }
        public decimal TaxExpense { get; set; }
        public string TreatAddress { get; set; }
        public string OtherObject { get; set; }
        public decimal ObjectSum { get; set; }
        public string KeepCategory { get; set; }
        public string OtherKeep { get; set; }
        public decimal KeepSum { get; set; }
        public string IsAccordNumber { get; set; }
        public string NotAccordReason { get; set; }
        public decimal ActualExpense { get; set; }
        public string IsAccordCost { get; set; }
        public decimal OverBudget { get; set; }
        public string ProcessMethod { get; set; }
        public string CustSuperMe { get; set; }
        public int Flag { get; set; }
        public string UnifyCode { get; set; }
        public string TreatTime { get; set; }
        public decimal TaxBaseAmount { get; set; }
        public string RequestRno { get; set; }
        public string Assignment { get; set; }
        public DateTime? HospDate { get; set; }
        public string IsTemp { get; set; }
        public string Company { get; set; }
        public DateTime? Mdate { get; set; }
        public DateTime? Cdate { get; set; }
        public string Cuser { get; set; }
        public string Muser { get; set; }
        public bool IsDeleted { get; set; }
        public decimal LastExpense { get; set; }
        public string DateDiffReason { get; set; }
        public decimal PaymentExpense { get; set; }
        public string AdvanceRno { get; set; }
        public int DelayDays { get; set; }
        public string DelayReason { get; set; }
        public DateTime? BackTime { get; set; }
        public int CarType { get; set; }
        public string City { get; set; }
        public DateTime? GoTime { get; set; }
        public decimal Journey { get; set; }
        public string Location { get; set; }
        public decimal Amount { get; set; }
        public string CompanyCode { get; set; }
        public string Destination { get; set; }
        public string Origin { get; set; }
        public string Passenger { get; set; }
        public string AgentEmplId { get; set; }
        public string BillNoAndSummary { get; set; }
        public decimal ImportTax { get; set; }
        public decimal TotalTaxAndFee { get; set; }
        public decimal TradePromotionFee { get; set; }
        public Guid SenarioId { get; set; }
        public string SenarionName { get; set; }
        public string DocNo { get; set; }
        public string Reference { get; set; }
        public List<departCost> DeptList { get; set; }
    }
}
