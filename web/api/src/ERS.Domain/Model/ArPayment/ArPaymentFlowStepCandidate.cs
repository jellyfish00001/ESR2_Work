namespace ERS.Model
{
    /// <summary>
    /// 繳款簽核組關暫存（寫入 ar_approval_flow 前）
    /// </summary>
    public class ArPaymentFlowStepCandidate
    {
        /// <summary>
        /// 關卡名稱（FinanceSignType Description）
        /// </summary>
        public string StepName { get; set; }

        /// <summary>
        /// 指派工號（多人以 ; 分隔）
        /// </summary>
        public string AssignedEmplids { get; set; }

        /// <summary>
        /// 指派姓名（多人以 ; 分隔）
        /// </summary>
        public string AssignedNames { get; set; }

        /// <summary>
        /// 指派部門（多人以 ; 分隔）
        /// </summary>
        public string AssignedDeptids { get; set; }
    }
}
