using System;
using System.Collections.Generic;
using System.Linq;
using ERS.DomainServices;
using ERS.DTO.ArCashCarryDetail;
using ERS.Entities;
using ERS.Entities.Approval;
using Shouldly;
using Xunit;

namespace ERS.ArCashCarryTests
{
    /// <summary>
    /// 繳款入賬明細檢視服務內規則測試：檢視／操作權（輸入為最新一輪流程，角色由呼叫端先檢查）、會計編輯存檔檢核（不碰 DB）
    /// </summary>
    public class ArCashCarryDomainServiceTests
    {
        private const string Rno = "202610050000182";
        private const string Finance1User = "K24020138";
        private const string SupervisorUser = "K24020139";
        private static readonly string Finance1 = ERSConsts.FinanceSignType.Finance1.ToValue();
        private static readonly string Pending = ERSConsts.FormStatus.PendingApproval.ToValue();
        private static readonly string Future = ERSConsts.FormStatus.FutureApproval.ToValue();
        private static readonly string Approved = ERSConsts.FormStatus.Approved.ToValue();

        /// <summary>
        /// 會計一仍為 future：即使在流程上也不可檢視
        /// </summary>
        [Fact]
        public void ResolveCarryAccess_BeforeFinance1_Hidden()
        {
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>
            {
                CreateFlow("Supervisor", Pending, Finance1User),
                CreateFlow(Finance1, Future, Finance1User),
            };

            ArCashCarryDomainService.ResolveCarryAccess(flows, Finance1User).ShouldBe((false, false));
        }

        /// <summary>
        /// 已到會計一但登入者不在本單任何步驟：不可檢視
        /// </summary>
        [Fact]
        public void ResolveCarryAccess_NotSignMember_Hidden()
        {
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>
            {
                CreateFlow("Supervisor", Approved, SupervisorUser),
                CreateFlow(Finance1, Pending, Finance1User),
            };

            ArCashCarryDomainService.ResolveCarryAccess(flows, "K99999999").ShouldBe((false, false));
        }

        /// <summary>
        /// 已到會計一、為本單簽核人但非會計一待簽人：只讀
        /// </summary>
        [Fact]
        public void ResolveCarryAccess_SignMemberNotFinance1_ReadOnly()
        {
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>
            {
                CreateFlow("Supervisor", Approved, SupervisorUser),
                CreateFlow(Finance1, Pending, Finance1User),
            };

            ArCashCarryDomainService.ResolveCarryAccess(flows, SupervisorUser).ShouldBe((true, false));
        }

        /// <summary>
        /// 會計一待簽人（多人 ; 分隔、含「工號 姓名」舊格式）：可檢視與操作
        /// </summary>
        [Theory]
        [InlineData("K00000001;K24020138")]
        [InlineData("K00000001 王小明;K24020138 陳大華")]
        public void ResolveCarryAccess_Finance1Pending_CanOperate(string assignee)
        {
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>
            {
                CreateFlow("Supervisor", Approved, SupervisorUser),
                CreateFlow(Finance1, Pending, assignee),
            };

            ArCashCarryDomainService.ResolveCarryAccess(flows, Finance1User).ShouldBe((true, true));
        }

        /// <summary>
        /// 會計一同意後：仍可檢視但不可操作
        /// </summary>
        [Fact]
        public void ResolveCarryAccess_Finance1Approved_ReadOnly()
        {
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>
            {
                CreateFlow(Finance1, Approved, Finance1User),
                CreateFlow("Finance 2", Pending, "K00000002"),
            };

            ArCashCarryDomainService.ResolveCarryAccess(flows, Finance1User).ShouldBe((true, false));
        }

        /// <summary>
        /// 無流程或未帶登入者：不可檢視
        /// </summary>
        [Fact]
        public void ResolveCarryAccess_EmptyInput_Hidden()
        {
            ArCashCarryDomainService.ResolveCarryAccess(new List<ArApprovalFlow>(), Finance1User)
                .ShouldBe((false, false));
            ArCashCarryDomainService.ResolveCarryAccess(
                new List<ArApprovalFlow> { CreateFlow(Finance1, Pending, Finance1User) }, " ")
                .ShouldBe((false, false));
        }

        /// <summary>
        /// 白名單欄寬：去空白後未超過不報錯，超過回 FieldTooLong（帶行號、欄位、上限）
        /// </summary>
        [Fact]
        public void CollectEditErrors_FieldLength()
        {
            ArCashCarrydetail detail = CreateDetail(Rno, 2);
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail> { detail };

            ArCashCarrydetailEditDto ok = new ArCashCarrydetailEditDto
            {
                Id = detail.Id,
                CusterCode = " C000000001 ",
                TradingPartner = new string('T', 20),
                LineText = new string('L', 50),
            };
            ArCashCarryDomainService.CollectEditErrors(Rno, new List<ArCashCarrydetailEditDto> { ok }, details)
                .ShouldBeEmpty();

            ArCashCarrydetailEditDto tooLong = new ArCashCarrydetailEditDto
            {
                Id = detail.Id,
                CusterCode = new string('C', 11),
                Asinmnt = new string('A', 19),
            };
            List<(string Key, object[] Args)> errors = ArCashCarryDomainService.CollectEditErrors(
                Rno, new List<ArCashCarrydetailEditDto> { tooLong }, details);

            errors.ShouldAllBe(e => e.Key == "ArCashCarry-FieldTooLong");
            errors.Select(e => (string)e.Args[1]).ShouldBe(new[] { "CusterCode", "Asinmnt" });
            errors[0].Args[0].ShouldBe(2);
            errors[0].Args[2].ShouldBe(10);
        }

        /// <summary>
        /// 明細不存在或屬於其他單號回 DetailIdNotFound
        /// </summary>
        [Fact]
        public void CollectEditErrors_OtherRno()
        {
            ArCashCarrydetail other = CreateDetail("202610050000185", 1);
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail> { other };
            List<ArCashCarrydetailEditDto> edits = new List<ArCashCarrydetailEditDto>
            {
                new ArCashCarrydetailEditDto { Id = other.Id, LineText = "x" },
                new ArCashCarrydetailEditDto { Id = Guid.NewGuid(), LineText = "y" },
            };

            ArCashCarryDomainService.CollectEditErrors(Rno, edits, details)
                .Select(e => e.Key)
                .ShouldBe(new[] { "ArCashCarry-DetailIdNotFound", "ArCashCarry-DetailIdNotFound" });
        }

        /// <summary>
        /// 複製：新 Id、清空 DocNo／SapMessage、標記 NEW、保留業務欄
        /// </summary>
        [Fact]
        public void CloneForInsert_ClearsSapAndMarksNew()
        {
            ArCashCarrydetail source = CreateDetail(Rno, 3);
            source.PostKey = "50";
            source.AcctCode = "42180000";
            source.Actamt1 = 100m;
            source.DocNo = "DOC1";
            source.SapMessage = "err";
            source.CusterCode = "C001";
            source.CashCarryHeadId = Guid.NewGuid();

            ArCashCarrydetail clone = ArCashCarryDomainService.CloneForInsert(source, DateTime.Now, Finance1User);

            clone.Id.ShouldNotBe(source.Id);
            clone.DocNo.ShouldBeNull();
            clone.SapMessage.ShouldBe(string.Empty);
            clone.HistoryUpdate.ShouldBe("[\"NEW\"]");
            clone.PostKey.ShouldBe("50");
            clone.AcctCode.ShouldBe("42180000");
            clone.Actamt1.ShouldBe(100m);
            clone.CusterCode.ShouldBe("C001");
            clone.CashCarryHeadId.ShouldBe(source.CashCarryHeadId);
            clone.Rno.ShouldBe(Rno);
        }

        /// <summary>
        /// 42180000 且 CusterCode 空才帶入表頭客戶碼
        /// </summary>
        [Fact]
        public void ApplyCusterCodeFromHead_OnlyWhenRequiredAndEmpty()
        {
            ArCashCarrydetail needFill = CreateDetail(Rno, 1);
            needFill.AcctCode = ERSConsts.ArCashCarry.AcctCodeRequireCustomer;
            ArCashCarryDomainService.ApplyCusterCodeFromHead(needFill, " CUST01 ");
            needFill.CusterCode.ShouldBe("CUST01");

            ArCashCarrydetail keep = CreateDetail(Rno, 2);
            keep.AcctCode = ERSConsts.ArCashCarry.AcctCodeRequireCustomer;
            keep.CusterCode = "EXIST";
            ArCashCarryDomainService.ApplyCusterCodeFromHead(keep, "CUST01");
            keep.CusterCode.ShouldBe("EXIST");

            ArCashCarrydetail other = CreateDetail(Rno, 3);
            other.AcctCode = "50000000";
            ArCashCarryDomainService.ApplyCusterCodeFromHead(other, "CUST01");
            other.CusterCode.ShouldBeNull();
        }

        /// <summary>
        /// Item 依序重編為 1..n
        /// </summary>
        [Fact]
        public void ResequenceItems_RenumbersFromOne()
        {
            List<ArCashCarrydetail> rows = new List<ArCashCarrydetail>
            {
                CreateDetail(Rno, 5),
                CreateDetail(Rno, 9),
            };
            ArCashCarryDomainService.ResequenceItems(rows);
            rows[0].Item.ShouldBe(1);
            rows[1].Item.ShouldBe(2);
        }

        /// <summary>
        /// 建立指定單號與行號的入賬明細
        /// </summary>
        private static ArCashCarrydetail CreateDetail(string rno, int item)
        {
            ArCashCarrydetail detail = new ArCashCarrydetail { Rno = rno, Item = item };
            detail.SetId(Guid.NewGuid());
            return detail;
        }

        /// <summary>
        /// 建立指定步驟、狀態與指派人的簽核流程
        /// </summary>
        private static ArApprovalFlow CreateFlow(string stepname, string status, string assignee)
        {
            ArApprovalFlow flow = new ArApprovalFlow
            {
                rno = Rno,
                count = 1,
                stepname = stepname,
                status = status,
                aassignedemplid = assignee,
            };
            flow.SetId(Guid.NewGuid());
            return flow;
        }
    }
}
