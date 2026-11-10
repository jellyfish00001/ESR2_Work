using System;
using System.Collections.Generic;
using System.Linq;
using ERS.DomainServices;
using ERS.Entities;
using ERS.Model.ArCashCarry;
using Shouldly;
using Xunit;
using CarryAccount = ERS.Model.ArCashCarry.ArCashCarryGeneralModel.CarryAccount;
using CarryConsts = ERS.ERSConsts.ArCashCarry;
using CarryLine = ERS.Model.ArCashCarry.ArCashCarryGeneralModel.CarryLine;

namespace ERS.ArCashCarryTests
{
    /// <summary>
    /// 繳款入賬明細純函式測試（U1～U13，不碰 DB）
    /// </summary>
    public class ArCashCarryHeadDetailDomainServiceTests
    {
        private const string Rno = "202606230000001";
        private static readonly DateTime Now = new DateTime(2026, 6, 30, 10, 0, 0);
        private static readonly DateTime SameMonth = new DateTime(2026, 6, 25);
        private static readonly DateTime CrossMonth = new DateTime(2026, 7, 2);

        /// <summary>
        /// 地區先正規化再取小數位：TW 0、CN 2，其他回 null
        /// </summary>
        [Theory]
        [InlineData(" tw ", 0)]
        [InlineData("CN", 2)]
        [InlineData("VN", null)]
        [InlineData(null, null)]
        public void ResolveAmountDecimals_NormalizesArea(string area, int? expected)
        {
            ArCashCarryHeadDetailDomainService.ResolveAmountDecimals(area).ShouldBe(expected);
        }

        /// <summary>
        /// carritem 取繳款明細 line_no；非正整數才用排序後的 1-based 序
        /// </summary>
        [Theory]
        [InlineData("3", 0, 3)]
        [InlineData("10", 1, 10)]
        [InlineData("", 1, 2)]
        [InlineData("A", 0, 1)]
        [InlineData("0", 2, 3)]
        public void ResolveCarryItem_UsesLineNo(string lineNo, int index, int expected)
        {
            ArCashCarryHeadDetailDomainService.ResolveCarryItem(lineNo, index).ShouldBe(expected);
        }

        /// <summary>
        /// 未入帳判斷不分大小寫
        /// </summary>
        [Fact]
        public void IsUnposted_IgnoresCase()
        {
            ArCashCarryHeadDetailDomainService.IsUnposted(new ArCashCarryhead { PostStatus = "unposted" }).ShouldBeTrue();
            ArCashCarryHeadDetailDomainService.IsUnposted(new ArCashCarryhead { PostStatus = "Posted" }).ShouldBeFalse();
        }

        /// <summary>
        /// U1 TW 多帳號含稅：稅額按帳號比例分攤、尾差放最後一筆
        /// </summary>
        [Fact]
        public void U1_Tw_MultiAccount_WithTax()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 70000m, 3333m, 30000m, 30000m, 10000m);
            List<ArCashCarrydetail> details = Build(model).CarryDetails;

            details.Count.ShouldBe(7);
            details.Select(d => d.Item).ShouldBe(new[] { 1, 2, 3, 4, 5, 6, 7 });
            details[0].PostKey.ShouldBe(CarryConsts.PostKeyDebitTw);
            details[0].Actamt1.ShouldBe(70000m);

            List<ArCashCarrydetail> gl = details.Where(d => d.AcctCode == "71260000").ToList();
            List<ArCashCarrydetail> tax = details.Where(d => d.AcctCode == "21401100").ToList();
            gl.Select(d => d.Actamt1).ShouldBe(new[] { 28572m, 28572m, 9523m });
            tax.Select(d => d.Actamt1).ShouldBe(new[] { 1428m, 1428m, 477m });
            gl.ShouldAllBe(d => d.PostKey == CarryConsts.PostKeyCredit);
            tax.ShouldAllBe(d => d.PostKey == CarryConsts.PostKeyCredit);
            ArCashCarryHeadDetailDomainService.CheckBalance(Rno, details, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U2 TW 未設 tax_gl_account：貸方只有 50 會科且為各帳號全額
        /// </summary>
        [Fact]
        public void U2_Tw_NoTaxGlAccount()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 70000m, 3333m, 30000m, 30000m, 10000m);
            model.Item.tax_gl_account = null;
            List<ArCashCarrydetail> details = Build(model).CarryDetails;

            details.Count.ShouldBe(4);
            details.Skip(1).Select(d => d.Actamt1).ShouldBe(new[] { 30000m, 30000m, 10000m });
            details.Skip(1).ShouldAllBe(d => d.AcctCode == "71260000");
            ArCashCarryHeadDetailDomainService.CheckBalance(Rno, details, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U3 TW 外幣換算：actamt2 取整（AwayFromZero），尾差調到最後一筆貸方
        /// </summary>
        [Fact]
        public void U3_Tw_ForeignCurrency_RoundingTail()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 70000m, 3333m, 30000m, 30000m, 10000m);
            model.Currency = "USD";
            model.Rate = 31.5m;
            model.ActualRate = 31.5m;
            List<ArCashCarrydetail> details = Build(model).CarryDetails;

            details[0].Actamt2.ShouldBe(2205000m);
            details.ShouldAllBe(d => d.Actamt2 == decimal.Truncate(d.Actamt2));
            details.Last().Actamt2.ShouldBe(15025m);
            // 稅貸方 TaxAmt＝未稅淨額及其 LC（≠ Actamt 稅額）
            details.Last().TaxAmt1.HasValue.ShouldBeTrue();
            details.Last().TaxAmt2.ShouldBe(
                AmountHelper.Exchange(details.Last().TaxAmt1.Value, 31.5m, model.AmountDecimals));
            details.Skip(1).Sum(d => d.Actamt2).ShouldBe(2205000m);
            ArCashCarryHeadDetailDomainService.CheckBalance(Rno, details, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U3 補充：TW 原幣含小數時取整
        /// </summary>
        [Fact]
        public void U3_Tw_DecimalAmount_RoundsAwayFromZero()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 1000.50m, null, 1000.50m);
            List<ArCashCarrydetail> details = Build(model).CarryDetails;

            details[0].Actamt1.ShouldBe(1001m);
            details[1].Actamt1.ShouldBe(1001m);
            ArCashCarryHeadDetailDomainService.CheckBalance(Rno, details, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U4 TW 欄位：ref1～3、txtcode、taxamt、reference、formcode
        /// </summary>
        [Fact]
        public void U4_Tw_Fields()
        {
            ArCashCarryGeneralModel model = Build(CreateModel("WHQ", CarryConsts.AreaTw, 1000m, 50m, 1000m));
            ArCashCarryhead head = model.CarryHeads.Single();
            ArCashCarrydetail debit = model.CarryDetails[0];
            ArCashCarrydetail gl = model.CarryDetails[1];
            ArCashCarrydetail tax = model.CarryDetails[2];

            head.Reference.ShouldBeNull();
            head.PostDate.ShouldBeNull();
            head.DocDate.ShouldBe(model.Head.cdate);
            head.Doctyp.ShouldBe(CarryConsts.DocTypeDr);
            head.PostStatus.ShouldBe(ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString());
            head.Seq.ShouldBe(1);

            debit.Ref1.ShouldBe("1");
            debit.Ref2.ShouldBe("06230000001");
            debit.Ref3.ShouldBe(Rno);
            debit.TxtCode.ShouldBe("65");
            debit.AcctCode.ShouldBe("0000012542");
            debit.Asinmnt.ShouldBe("K24020138");
            debit.TaxAmt1.ShouldBeNull();

            gl.Ref1.ShouldBe("1");
            gl.Ref2.ShouldBe("06230000001");
            gl.Ref3.ShouldBe(Rno);
            gl.TxtCode.ShouldBeNull();
            gl.OrderNo.ShouldBeNull();

            tax.Ref1.ShouldBe(string.Empty);
            tax.Ref2.ShouldBeNull();
            tax.Ref3.ShouldBeNull();
            tax.TxtCode.ShouldBe("65");
            tax.Actamt1.ShouldBe(50m);
            tax.TaxAmt1.ShouldBe(950m);
            tax.TaxAmt2.ShouldBe(950m);
            tax.Asinmnt.ShouldBeNull();
            tax.CostCenter.ShouldBeNull();

            model.CarryDetails.ShouldAllBe(d => d.Ref == null);
            model.CarryDetails.ShouldAllBe(d => d.FormCode == CarryConsts.FormCode);
            model.CarryDetails.ShouldAllBe(d => d.Acctant == null);
            model.CarryDetails.ShouldAllBe(d => d.LineText == string.Empty);
        }

        /// <summary>
        /// U4 補充：遺失賠償／特賣 50 會科帶 Project Code，未填放 DEPT
        /// </summary>
        [Fact]
        public void U4_Tw_ProjectOrder()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 1000m, null, 1000m);
            model.UseProjectOrder = true;
            Build(model).CarryDetails[1].OrderNo.ShouldBe(CarryConsts.OrderDefaultDept);

            model.Lines[0].Detail.project_code = "P123";
            Build(model).CarryDetails[1].OrderNo.ShouldBe("P123");
        }

        /// <summary>
        /// U5 CN WZS：借方 09＋O、reference＝rno、ch postdate 放空／docdate＝h.cdate、稅金行保留 taxamt、linetext 格式
        /// </summary>
        [Fact]
        public void U5_Cn_Wzs_Fields()
        {
            ArCashCarryGeneralModel model = Build(CreateModel("WZS", CarryConsts.AreaCn, 500m, 30m, 500m));
            ArCashCarrydetail debit = model.CarryDetails[0];
            ArCashCarrydetail gl = model.CarryDetails[1];
            ArCashCarrydetail tax = model.CarryDetails[2];

            model.CarryHeads[0].Reference.ShouldBe(Rno);
            model.CarryHeads[0].PostDate.ShouldBeNull();
            model.CarryHeads[0].DocDate.ShouldBe(model.Head.cdate);
            debit.PostKey.ShouldBe(CarryConsts.PostKeyDebitCn);
            debit.SpecGl.ShouldBe(CarryConsts.SpecGlDebitCn);
            debit.LineText.ShouldBe("2026/06 收E01罰款");
            debit.Asinmnt.ShouldBe(Rno);
            debit.TaxAmt1.ShouldBeNull();
            gl.LineText.ShouldBe("2026/06 收王小明繳E01罰款");
            gl.Asinmnt.ShouldBe("7105N");
            gl.SpecGl.ShouldBeNull();
            gl.TxtCode.ShouldBeNull();
            gl.TaxAmt1.ShouldBeNull();
            tax.TxtCode.ShouldBe("65");
            tax.Actamt1.ShouldBe(30m);
            tax.TaxAmt1.ShouldBe(470m);
            tax.TaxAmt2.ShouldBe(470m);
            model.CarryDetails.ShouldAllBe(d => d.Ref == Rno);
            model.CarryDetails.ShouldAllBe(d => d.Ref1 == string.Empty && d.Ref2 == null && d.Ref3 == null);
            model.CarryDetails.ShouldAllBe(d => d.CostCenter == "CDKH1000");
        }

        /// <summary>
        /// U6 CN WCD／WCQ：ch postdate 放空（入帳 Job 帶入）、docdate＝h.cdate
        /// </summary>
        [Theory]
        [InlineData("WCD")]
        [InlineData("WCQ")]
        public void U6_Cn_HeadDateIsCdate(string company)
        {
            ArCashCarryGeneralModel model = Build(CreateModel(company, CarryConsts.AreaCn, 500m, null, 500m));

            model.CarryHeads[0].PostDate.ShouldBeNull();
            model.CarryHeads[0].DocDate.ShouldBe(model.Head.cdate);
            model.CarryDetails[0].PostKey.ShouldBe(CarryConsts.PostKeyDebitCn);
            model.CarryDetails.Count.ShouldBe(2);
            ArCashCarryHeadDetailDomainService.CheckBalance(Rno, model.CarryDetails, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U7 DocType 逐筆判定：同月 DR、跨月 SA、兩筆明細各一類回 DR＋SA、單筆明細內帳號混合回錯
        /// </summary>
        [Fact]
        public void U7_DocType()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 60000m, null, 30000m, 30000m);
            ArCashCarryHeadDetailDomainService.ResolveDocTypes(model).ShouldBe(new[] { CarryConsts.DocTypeDr });
            model.Lines[0].DocType.ShouldBe(CarryConsts.DocTypeDr);

            model.Lines[0].Accounts.ForEach(a => a.TxnTime = CrossMonth);
            ArCashCarryHeadDetailDomainService.ResolveDocTypes(model).ShouldBe(new[] { CarryConsts.DocTypeSa });

            AddLine(model, 500m, SameMonth);
            ArCashCarryHeadDetailDomainService.ResolveDocTypes(model)
                .ShouldBe(new[] { CarryConsts.DocTypeDr, CarryConsts.DocTypeSa });
            model.Lines[1].DocType.ShouldBe(CarryConsts.DocTypeDr);

            model.Lines[0].Accounts[0].TxnTime = SameMonth;
            model.Lines[1].Accounts[0].TxnTime = null;
            ArCashCarryHeadDetailDomainService.ResolveDocTypes(model).ShouldBeEmpty();
            model.Errors.Count.ShouldBe(2);
            model.Errors[0].Key.ShouldBe("ArCashCarry-MixedDocType");
            model.Errors[0].Args.ShouldBe(new object[] { Rno, "1" });
            model.Errors[1].Key.ShouldBe("ArCashCarry-TxnTimeNotFound");
            model.Errors[1].Args.ShouldBe(new object[] { Rno, "2" });
        }

        /// <summary>
        /// U8 單內多幣別回錯、非 TW／CN 地區（例 VN）回不支援
        /// </summary>
        [Fact]
        public void U8_MultiCurrency_And_UnsupportedArea()
        {
            List<ArPaymentDetail> mixed = new List<ArPaymentDetail>
            {
                new ArPaymentDetail { currency = "NTD" },
                new ArPaymentDetail { currency = "USD" }
            };
            ArCashCarryHeadDetailDomainService.ResolveSingleCurrency(mixed).ShouldBeNull();
            ArCashCarryHeadDetailDomainService.ResolveSingleCurrency(new[] { new ArPaymentDetail { currency = "NTD" } })
                .ShouldBe("NTD");

            ArCashCarryGeneralModel model = CreateModel("WVN", "VN", 500m, null, 500m);
            ArCashCarryHeadDetailDomainService.ResolveDocTypes(model);
            ArCashCarryHeadDetailDomainService.BuildCarryHeadAndDetails(
                model, CarryConsts.DocTypeDr, 1, "0000001", "202606300000002", Now);
            model.IsValid.ShouldBeFalse();
            model.Errors.Single().Key.ShouldBe("ArCashCarry-CompanyNotSupported");
            model.CarryHeads.ShouldBeEmpty();
        }

        /// <summary>
        /// U9 Finance1 檢核：42180000 須客戶代碼與 trading partner、欄寬超過回錯
        /// </summary>
        [Fact]
        public void U9_Finance1Errors()
        {
            ArCashCarryGeneralModel model = CreateModel("WCD", CarryConsts.AreaCn, 500m, null, 500m);
            model.Item.gl_account = CarryConsts.AcctCodeRequireCustomer;
            Build(model);
            ArCashCarryhead head = model.CarryHeads.Single();
            List<ArCashCarrydetail> details = model.CarryDetails;

            ArCashCarryDomainService.CollectFinance1Errors(Rno, head, details, model.AmountDecimals)
                .ShouldContain(e => e.Key == "ArCashCarry-CustomerTradingPartnerRequired");

            details[1].CusterCode = "C001";
            details[1].TradingPartner = "TP01";
            ArCashCarryDomainService.CollectFinance1Errors(Rno, head, details, model.AmountDecimals).ShouldBeEmpty();

            details[1].Asinmnt = new string('A', 19);
            ArCashCarryDomainService.CollectFinance1Errors(Rno, head, details, model.AmountDecimals)
                .ShouldContain(e => e.Key == "ArCashCarry-FieldTooLong" && (string)e.Args[1] == "Asinmnt");

            details[1].CusterCode = null;
            details[1].Actamt1 += 1m;
            List<string> keys = ArCashCarryDomainService
                .CollectFinance1Errors(Rno, head, details, model.AmountDecimals)
                .Select(e => e.Key)
                .ToList();
            keys.ShouldBe(new[]
            {
                "ArCashCarry-Unbalanced",
                "ArCashCarry-CustomerTradingPartnerRequired",
                "ArCashCarry-FieldTooLong"
            });

            ArCashCarryDomainService.CollectFinance1Errors(Rno, null, new List<ArCashCarrydetail>(), model.AmountDecimals)
                .ShouldContain(e => e.Key == "ArCashCarry-NotGenerated");
        }

        /// <summary>
        /// U11 TW 跨月 SA：先 50 再加總產 40（customer_code），借貸平衡；貸方 Assignment＝gl_account、借方＝事項＋月日
        /// </summary>
        [Fact]
        public void U11_Tw_Sa_Debit40FromCreditSum()
        {
            ArCashCarryGeneralModel model = CreateModel("WHQ", CarryConsts.AreaTw, 70000m, 3333m, 30000m, 30000m, 10000m);
            model.Lines[0].Accounts.ForEach(a => a.TxnTime = CrossMonth);
            Build(model);

            ArCashCarryhead head = model.CarryHeads.Single();
            List<ArCashCarrydetail> details = model.CarryDetails;
            head.Doctyp.ShouldBe(CarryConsts.DocTypeSa);
            head.Seq.ShouldBe(1);
            details.Count.ShouldBe(7);
            details.ShouldAllBe(d => d.DocTyp == CarryConsts.DocTypeSa && d.Seq == 1);
            details.Select(d => d.Item).ShouldBe(new[] { 1, 2, 3, 4, 5, 6, 7 });

            List<ArCashCarrydetail> credits = details.Where(d => d.PostKey == CarryConsts.PostKeyCredit).ToList();
            ArCashCarrydetail debit = details.Single(d => d.PostKey == CarryConsts.PostKeyDebitSa);
            credits.Count.ShouldBe(6);
            debit.Item.ShouldBe(7);
            debit.AcctCode.ShouldBe("0000012542");
            debit.Actamt1.ShouldBe(credits.Sum(c => c.Actamt1));
            debit.Actamt1.ShouldBe(70000m);
            debit.Asinmnt.ShouldBe("E01罰款0702");
            debit.LineText.ShouldBe("2026/07 收王小明繳E01罰款");
            debit.Ref1.ShouldBe(CarryConsts.Ref1Tw);
            debit.Ref3.ShouldBe(Rno);

            details.Where(d => d.AcctCode == "21401100").Select(d => d.Actamt1).ShouldBe(new[] { 1428m, 1428m, 477m });
            credits.ShouldAllBe(d => d.Asinmnt == "71260000");
            credits.ShouldAllBe(d => d.LineText == "2026/07 收王小明繳E01罰款");
            credits[0].Ref1.ShouldBe(CarryConsts.Ref1Tw);
            credits[0].Ref3.ShouldBe(Rno);

            ArCashCarryHeadDetailDomainService.CheckHeadBalance(Rno, head, details, model.AmountDecimals).Key.ShouldBeNull();
            ArCashCarryDomainService.CollectFinance1Errors(Rno, head, details, model.AmountDecimals).ShouldBeEmpty();
        }

        /// <summary>
        /// U12 同單 DR＋SA：產生兩筆 ch（DR seq 1、SA seq 2），item 各自從 1 起算，DR 借貸平衡
        /// </summary>
        [Fact]
        public void U12_MixedSlip_DrAndSaHeads()
        {
            ArCashCarryGeneralModel model = CreateModel("WCD", CarryConsts.AreaCn, 500m, 30m, 500m);
            AddLine(model, 800m, CrossMonth);
            Build(model);

            model.CarryHeads.Count.ShouldBe(2);
            ArCashCarryhead dr = model.CarryHeads[0];
            ArCashCarryhead sa = model.CarryHeads[1];
            dr.Doctyp.ShouldBe(CarryConsts.DocTypeDr);
            dr.Seq.ShouldBe(1);
            sa.Doctyp.ShouldBe(CarryConsts.DocTypeSa);
            sa.Seq.ShouldBe(2);
            sa.CarryNo.ShouldBe("0000002");

            List<ArCashCarrydetail> drDetails = model.CarryDetails.Where(d => d.CashCarryHeadId == dr.Id).ToList();
            List<ArCashCarrydetail> saDetails = model.CarryDetails.Where(d => d.CashCarryHeadId == sa.Id).ToList();
            drDetails.Select(d => d.Item).ShouldBe(new[] { 1, 2, 3 });
            drDetails[0].PostKey.ShouldBe(CarryConsts.PostKeyDebitCn);
            drDetails.ShouldAllBe(d => d.CarryItem == 1 && d.Seq == 1 && d.DocTyp == CarryConsts.DocTypeDr);
            saDetails.Count.ShouldBe(2);
            ArCashCarrydetail saCredit = saDetails.Single(d => d.PostKey == CarryConsts.PostKeyCredit);
            ArCashCarrydetail saDebit = saDetails.Single(d => d.PostKey == CarryConsts.PostKeyDebitSa);
            saCredit.Item.ShouldBe(1);
            saCredit.CarryItem.ShouldBe(2);
            saCredit.Seq.ShouldBe(2);
            saCredit.CarryNo.ShouldBe("0000002");
            saCredit.Actamt1.ShouldBe(800m);
            saCredit.Asinmnt.ShouldBe("71260000");
            saCredit.LineText.ShouldBe("2026/07 收李大華繳E01罰款");
            saDebit.Item.ShouldBe(2);
            saDebit.Actamt1.ShouldBe(800m);
            saDebit.AcctCode.ShouldBe("0000012542");
            saDebit.SpecGl.ShouldBeNull();
            ArCashCarryHeadDetailDomainService.CheckHeadBalance(Rno, dr, drDetails, model.AmountDecimals).Key.ShouldBeNull();
            ArCashCarryHeadDetailDomainService.CheckHeadBalance(Rno, sa, saDetails, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// U13 SA A09：Assignment＝XINZI＋收款年月＋"-"＋company，Line Text＝填單年月繳回收款年月＋事項＋銀行＋company
        /// </summary>
        [Fact]
        public void U13_Sa_SalaryRefund()
        {
            ArCashCarryGeneralModel model = CreateModel("WZS", CarryConsts.AreaCn, 500m, null, 500m);
            model.Item.payment_subject_module = CarryConsts.ModuleSalaryRefund;
            model.Lines[0].Detail.bank_name = "招商銀行";
            model.Lines[0].Accounts.ForEach(a => a.TxnTime = CrossMonth);
            Build(model);

            model.CarryDetails.Count.ShouldBe(2);
            ArCashCarrydetail credit = model.CarryDetails.Single(d => d.PostKey == CarryConsts.PostKeyCredit);
            ArCashCarrydetail debit = model.CarryDetails.Single(d => d.PostKey == CarryConsts.PostKeyDebitSa);
            credit.Asinmnt.ShouldBe("XINZI202607-WZS");
            credit.LineText.ShouldBe("2026/06繳回2026/07E01罰款-招商銀行WZS");
            debit.Asinmnt.ShouldBe("XINZI202607-WZS");
            debit.LineText.ShouldBe("2026/06繳回2026/07E01罰款-招商銀行WZS");
            debit.Actamt1.ShouldBe(500m);
            debit.AcctCode.ShouldBe("0000012542");
            debit.SpecGl.ShouldBeNull();
            ArCashCarryHeadDetailDomainService.CheckHeadBalance(
                Rno, model.CarryHeads.Single(), model.CarryDetails, model.AmountDecimals).Key.ShouldBeNull();
        }

        /// <summary>
        /// 依產製流程逐類建構 ch／cd 並斷言無錯誤（carryno 依序 0000001 起）
        /// </summary>
        private static ArCashCarryGeneralModel Build(ArCashCarryGeneralModel model)
        {
            model.CarryHeads.Clear();
            model.CarryDetails.Clear();
            model.CreditAccounts.Clear();
            List<string> docTypes = ArCashCarryHeadDetailDomainService.ResolveDocTypes(model);
            for (int i = 0; i < docTypes.Count; i++)
            {
                string carryNo = (i + 1).ToString("D7");
                ArCashCarryHeadDetailDomainService.BuildCarryHeadAndDetails(
                    model, docTypes[i], i + 1, carryNo, "20260630000000" + (i + 2), Now);
            }

            model.IsValid.ShouldBeTrue();
            return model;
        }

        /// <summary>
        /// 加一筆單帳號明細（付款人李大華）
        /// </summary>
        private static void AddLine(ArCashCarryGeneralModel model, decimal amount, DateTime txnTime)
        {
            int carryItem = model.Lines.Count + 1;
            ArPaymentDetail detail = new ArPaymentDetail
            {
                rno = Rno,
                line_no = carryItem.ToString(),
                amount = amount,
                currency = "NTD",
                payer_name = "李大華"
            };
            CarryLine line = new CarryLine { Detail = detail, CarryItem = carryItem };
            line.Accounts.Add(new CarryAccount { BankAccount = "W" + carryItem, Amount = amount, TxnTime = txnTime });
            model.Lines.Add(line);
        }

        /// <summary>
        /// 組單筆明細的測試 model（帳號金額依傳入順序）
        /// </summary>
        private static ArCashCarryGeneralModel CreateModel(
            string company,
            string area,
            decimal amount,
            decimal? tax,
            params decimal[] accountAmounts)
        {
            ArPaymentHead head = new ArPaymentHead
            {
                rno = Rno,
                company = company,
                customer_code = "0000012542",
                payment_method = "QR",
                payment_type = "AR02",
                payment_subject = "E01罰款",
                applicant_name = "測試者",
                cdate = new DateTime(2026, 6, 23, 9, 0, 0)
            };
            ArSysPaymentItem item = new ArSysPaymentItem
            {
                company = company,
                payment_type_code = "AR02",
                payment_subject = "E01罰款",
                gl_account = "71260000",
                tax_gl_account = "21401100",
                tax_code = "65",
                cost_center = "CDKH1000",
                profit_center = "PCW000",
                assignment = "7105N"
            };
            ArPaymentDetail detail = new ArPaymentDetail
            {
                rno = Rno,
                line_no = "1",
                amount = amount,
                tax_amount = tax,
                currency = "NTD",
                payer_name = "王小明"
            };
            CarryLine line = new CarryLine { Detail = detail, CarryItem = 1 };
            foreach (decimal accountAmount in accountAmounts)
            {
                line.Accounts.Add(new CarryAccount
                {
                    BankAccount = "V" + line.Accounts.Count,
                    Amount = accountAmount,
                    TxnTime = new DateTime(2026, 6, 25)
                });
            }

            return new ArCashCarryGeneralModel
            {
                Rno = Rno,
                UserId = "tester",
                Area = area,
                AmountDecimals = ArCashCarryHeadDetailDomainService.ResolveAmountDecimals(area) ?? 0,
                Head = head,
                Item = item,
                CompanyInfo = new BDCompanyCategory { CompanySap = "L600", BaseCurrency = "NTD", Area = area },
                Currency = "NTD",
                Rate = 1m,
                ActualRate = 1m,
                ApplicantEmplid = "K24020138",
                Lines = new List<CarryLine> { line }
            };
        }
    }
}
