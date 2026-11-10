using ERS.DomainServices;
using Shouldly;
using Xunit;

namespace ERS.DomainServices
{
    /// <summary>
    /// GenerateStage1 同產 Stage2 門檻
    /// </summary>
    public class ArPaymentApprovalStage2GateTests
    {
        /// <summary>
        /// 現金無論繳款狀態都要產 Stage2；非現金僅 Paid／IncorrectAmount
        /// </summary>
        [Theory]
        [InlineData("CASH", "Unpaid", true)]
        [InlineData("CASH", "Paid", true)]
        [InlineData("CASH", "IncorrectAmount", true)]
        [InlineData("QR", "Unpaid", false)]
        [InlineData("QR", "Paid", true)]
        [InlineData("REMIT", "IncorrectAmount", true)]
        [InlineData("REMIT", "Unpaid", false)]
        public void ShouldGenerateStage2OnSubmit_CashOrPaid(string method, string checkStatus, bool expected)
        {
            ArPaymentApprovalDomainService
                .ShouldGenerateStage2OnSubmit(checkStatus, method)
                .ShouldBe(expected);
        }
    }
}
