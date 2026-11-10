using System;
using System.Collections.Generic;
using ERS.DomainServices;
using ERS.DTO.ArFinancePendingAccount;
using ERS.Entities;
using Shouldly;
using Xunit;
using CarryConsts = ERS.ERSConsts.ArCashCarry;

namespace ERS.ArAccountReportTests
{
    /// <summary>
    /// 入賬清單明細報表服務內規則測試（不碰 DB）
    /// </summary>
    public class ArAccountReportDomainServiceTests
    {
        private const string Rno = "202610050000182";
        private const string CarryNo = "0000183";
        private const string UserId = "9904208";

        /// <summary>
        /// 借貸各 1000 時金額只算貸方，不翻倍
        /// </summary>
        [Fact]
        public void SumCreditAmount_DebitAndCredit_ReturnsCreditOnly()
        {
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail>
            {
                CreateDetail(1, CarryConsts.PostKeyDebitTw, 1000m),
                CreateDetail(2, CarryConsts.PostKeyCredit, 1000m),
            };

            ArAccountReportDomainService.SumCreditAmount(details).ShouldBe(1000m);
        }

        /// <summary>
        /// 多筆貸方（含稅額分攤）加總；CN 借方 09 亦排除
        /// </summary>
        [Fact]
        public void SumCreditAmount_MultipleCredit_SumsAllCredit()
        {
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail>
            {
                CreateDetail(1, CarryConsts.PostKeyDebitCn, 1050m),
                CreateDetail(2, CarryConsts.PostKeyCredit, 1000m),
                CreateDetail(3, CarryConsts.PostKeyCredit, 50m),
            };

            ArAccountReportDomainService.SumCreditAmount(details).ShouldBe(1050m);
        }

        /// <summary>
        /// 只有貸方行時直接加總
        /// </summary>
        [Fact]
        public void SumCreditAmount_CreditOnly_ReturnsSum()
        {
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail>
            {
                CreateDetail(1, CarryConsts.PostKeyCredit, 800m),
            };

            ArAccountReportDomainService.SumCreditAmount(details).ShouldBe(800m);
        }

        /// <summary>
        /// 空集合或 null 回 0
        /// </summary>
        [Fact]
        public void SumCreditAmount_EmptyOrNull_ReturnsZero()
        {
            ArAccountReportDomainService.SumCreditAmount(new List<ArCashCarrydetail>()).ShouldBe(0m);
            ArAccountReportDomainService.SumCreditAmount(null).ShouldBe(0m);
        }

        /// <summary>
        /// Reverse 僅 Posted 且登入者為入賬會計
        /// </summary>
        [Theory]
        [InlineData("Posted", "9904208", "9904208", true)]
        [InlineData("posted", "9904208/林會計", "9904208", true)]
        [InlineData("Posted", "9904208", "K24020138", false)]
        [InlineData("Unposted", "9904208", "9904208", false)]
        [InlineData("ApprovedReversed", "9904208", "9904208", false)]
        [InlineData("Posted", null, "9904208", false)]
        [InlineData("Posted", "9904208", null, false)]
        public void CanReverse_Conditions(string postStatus, string acctant, string userId, bool expected)
        {
            ArAccountReportDomainService.CanReverse(postStatus, acctant, userId).ShouldBe(expected);
        }

        /// <summary>
        /// 更新傳票號僅 ApprovedReversed 且登入者為入賬會計
        /// </summary>
        [Theory]
        [InlineData("ApprovedReversed", "9904208", "9904208", true)]
        [InlineData("ApprovedReversed", " 9904208 / 林會計 ", "9904208", true)]
        [InlineData("ApprovedReversed", "9904208", "K24020138", false)]
        [InlineData("Posted", "9904208", "9904208", false)]
        [InlineData("Reversed", "9904208", "9904208", false)]
        public void CanUpdateDocNo_Conditions(string postStatus, string acctant, string userId, bool expected)
        {
            ArAccountReportDomainService.CanUpdateDocNo(postStatus, acctant, userId).ShouldBe(expected);
        }

        /// <summary>
        /// acctant 取斜線前工號並去空白
        /// </summary>
        [Theory]
        [InlineData("9904208/林會計", "9904208")]
        [InlineData(" 9904208 ", "9904208")]
        [InlineData("9904208", "9904208")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void ExtractEmplid_Cases(string acctant, string expected)
        {
            ArAccountReportDomainService.ExtractEmplid(acctant).ShouldBe(expected);
        }

        /// <summary>
        /// 有姓名顯示工號/姓名，無姓名只顯示工號
        /// </summary>
        [Fact]
        public void FormatAcctant_WithAndWithoutName()
        {
            Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { UserId, "林會計" },
                { "K24020138", "" },
            };

            ArAccountReportDomainService.FormatAcctant(UserId, names).ShouldBe("9904208/林會計");
            ArAccountReportDomainService.FormatAcctant("K24020138", names).ShouldBe("K24020138");
            ArAccountReportDomainService.FormatAcctant("A00231", null).ShouldBe("A00231");
            ArAccountReportDomainService.FormatAcctant(string.Empty, names).ShouldBe(string.Empty);
        }

        /// <summary>
        /// 明細映射：欄位對應、金額兩位小數、可空稅額為 null
        /// </summary>
        [Fact]
        public void MapDetail_MapsFieldsAndFormatsAmount()
        {
            DateTime docDate = new DateTime(2026, 10, 5, 15, 25, 51);
            ArCashCarrydetail detail = CreateDetail(2, CarryConsts.PostKeyCredit, 1000m);
            detail.DocDate = docDate;
            detail.CompanySap = "L600";
            detail.BaseCurr = "NTD";
            detail.Rate = 1m;
            detail.DocHead = Rno;
            detail.DocTyp = "DR";
            detail.AcctCode = "71260000";
            detail.Actamt2 = 1000.5m;
            detail.CostCenter = "HQMLLF00";
            detail.LineText = "AGENT-TEST";
            detail.TaxAmt1 = 47.6m;
            detail.TaxAmt2 = null;

            ArFinancePendingAccountDetailDto dto = ArAccountReportDomainService.MapDetail(detail);

            dto.CarryNo.ShouldBe(CarryNo);
            dto.Rno.ShouldBe(Rno);
            dto.Seq.ShouldBe(1);
            dto.Item.ShouldBe(2);
            dto.DocDate.ShouldBe(docDate);
            dto.CompanySap.ShouldBe("L600");
            dto.BaseCurr.ShouldBe("NTD");
            dto.Rate.ShouldBe(1m);
            dto.PostKey.ShouldBe(CarryConsts.PostKeyCredit);
            dto.AcctCode.ShouldBe("71260000");
            dto.Actamt1.ShouldBe("1000.00");
            dto.Actamt2.ShouldBe("1000.50");
            dto.TaxAmt1.ShouldBe("47.60");
            dto.TaxAmt2.ShouldBeNull();
            dto.CostCenter.ShouldBe("HQMLLF00");
            dto.LineText.ShouldBe("AGENT-TEST");
        }

        /// <summary>
        /// 明細映射：補充業務欄位（項次、參考號、表單代碼、SAP 欄位、會計、公司別）
        /// </summary>
        [Fact]
        public void MapDetail_MapsSupplementaryFields()
        {
            ArCashCarrydetail detail = CreateDetail(2, CarryConsts.PostKeyCredit, 1000m);
            detail.CarryItem = 1;
            detail.Ref1 = "1";
            detail.Ref2 = "10050000182";
            detail.Ref3 = Rno;
            detail.MtrlDiv = "MD";
            detail.SalsDiv = "SD";
            detail.TradingPartner = "TP";
            detail.FormCode = "CASH_AR";
            detail.Pname = "PNAME-TEST";
            detail.Lieyi = "X";
            detail.Zlhyd = "ZL01";
            detail.Acctant = "9904208";
            detail.SetCompany("WHQ");

            ArFinancePendingAccountDetailDto dto = ArAccountReportDomainService.MapDetail(detail);

            dto.CarryItem.ShouldBe(1);
            dto.Ref1.ShouldBe("1");
            dto.Ref2.ShouldBe("10050000182");
            dto.Ref3.ShouldBe(Rno);
            dto.MtrlDiv.ShouldBe("MD");
            dto.SalsDiv.ShouldBe("SD");
            dto.TradingPartner.ShouldBe("TP");
            dto.FormCode.ShouldBe("CASH_AR");
            dto.Pname.ShouldBe("PNAME-TEST");
            dto.Lieyi.ShouldBe("X");
            dto.Zlhyd.ShouldBe("ZL01");
            dto.Acctant.ShouldBe("9904208");
            dto.Company.ShouldBe("WHQ");
        }

        /// <summary>
        /// 建立指定行號、過賬碼與本幣金額的入賬明細
        /// </summary>
        private static ArCashCarrydetail CreateDetail(int item, string postKey, decimal actamt1)
        {
            ArCashCarrydetail detail = new ArCashCarrydetail
            {
                CarryNo = CarryNo,
                Rno = Rno,
                Seq = 1,
                Item = item,
                PostKey = postKey,
                Actamt1 = actamt1,
            };
            detail.SetId(Guid.NewGuid());
            return detail;
        }
    }
}
