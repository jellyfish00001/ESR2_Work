using System;

namespace ERS.DTO.Payment
{
    public class CashPaymentHeadDto
    {
        public string company { get; set; }
        public string SysNo { get; set; }
        public int SysItem { get; set; }
        public string Bank { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal Amt { get; set; }

        public string PaymenRecipient { get; set; }
        public string Identification { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentDocNo { get; set; }
        public string Status { get; set; }
        public string AssignedEmplid { get; set; }
        public string AssignedName { get; set; }
        public string ApproverEmplid { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApproverDate { get; set; }
        public string ApproverRemark { get; set; }
        public DateTime? cdate { get; set; }
        public string cuser { get; set; }
    }
}
