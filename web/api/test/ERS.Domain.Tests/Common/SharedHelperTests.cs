using System.Collections.Generic;
using System.Linq;
using ERS.Entities;
using Shouldly;
using Xunit;

namespace ERS.CommonTests
{
    /// <summary>
    /// AmountHelper／StringHelper／FieldLengthHelper 共用方法測試
    /// </summary>
    public class SharedHelperTests
    {
        /// <summary>
        /// 四捨五入採 AwayFromZero，匯率換算後依小數位四捨五入
        /// </summary>
        [Fact]
        public void AmountHelper_Round_And_Exchange()
        {
            AmountHelper.Round(2.5m, 0).ShouldBe(3m);
            AmountHelper.Round(-2.5m, 0).ShouldBe(-3m);
            AmountHelper.Round(1.005m, 2).ShouldBe(1.01m);
            AmountHelper.Exchange(100.01m, 31.5m, 0).ShouldBe(3150m);
            AmountHelper.Exchange(100.01m, 7.1234m, 2).ShouldBe(712.41m);
        }

        /// <summary>
        /// 比例分攤：每筆四捨五入，尾差放最後一筆，總和等於原總額
        /// </summary>
        [Fact]
        public void AmountHelper_Allocate_TailToLast()
        {
            List<decimal> parts = AmountHelper.Allocate(3333m, new List<decimal> { 30000m, 30000m, 10000m }, 0);

            parts.ShouldBe(new[] { 1428m, 1428m, 477m });
            parts.Sum().ShouldBe(3333m);
            AmountHelper.Allocate(100m, new List<decimal>(), 0).ShouldBeEmpty();
            AmountHelper.Allocate(100m, new List<decimal> { 0m, 0m }, 0).ShouldBe(new[] { 0m, 100m });
        }

        /// <summary>
        /// 依小數位比對金額
        /// </summary>
        [Fact]
        public void AmountHelper_IsEqual()
        {
            AmountHelper.IsEqual(100.004m, 100m, 2).ShouldBeTrue();
            AmountHelper.IsEqual(100.01m, 100m, 2).ShouldBeFalse();
            AmountHelper.IsEqual(100.4m, 100m, 0).ShouldBeTrue();
        }

        /// <summary>
        /// 截斷與取尾碼（null、長度不足回原值）
        /// </summary>
        [Fact]
        public void StringHelper_Truncate_And_TakeRight()
        {
            StringHelper.Truncate("ABCDE", 3).ShouldBe("ABC");
            StringHelper.Truncate("AB", 3).ShouldBe("AB");
            StringHelper.Truncate(null, 3).ShouldBeNull();
            StringHelper.TakeRight("202606230000001", 11).ShouldBe("06230000001");
            StringHelper.TakeRight("AB", 3).ShouldBe("AB");
            StringHelper.TakeRight(null, 3).ShouldBeNull();
        }

        /// <summary>
        /// 工號清單比對：; 與 , 皆可分隔、去空白、不分大小寫，空值回 false
        /// </summary>
        [Fact]
        public void StringHelper_ContainsId()
        {
            StringHelper.ContainsId("K001;k002", "K002").ShouldBeTrue();
            StringHelper.ContainsId("K001, K003", "K003").ShouldBeTrue();
            StringHelper.ContainsId("K001;K002", "K00").ShouldBeFalse();
            StringHelper.ContainsId(null, "K001").ShouldBeFalse();
            StringHelper.ContainsId("K001", " ").ShouldBeFalse();
            StringHelper.ContainsId("K001 王小明;K002 陳大華", "K002").ShouldBeTrue();
        }

        /// <summary>
        /// 工號清單拆分：每段取空白前工號、去重不分大小寫
        /// </summary>
        [Fact]
        public void StringHelper_SplitIds()
        {
            StringHelper.SplitIds("K001 王小明; k001,K002").ShouldBe(new List<string> { "K001", "K002" });
            StringHelper.SplitIds(" ").ShouldBeEmpty();
        }

        /// <summary>
        /// 代碼正規化：去空白、轉大寫，null 回空字串
        /// </summary>
        [Fact]
        public void StringHelper_NormalizeCode()
        {
            StringHelper.NormalizeCode(" tw ").ShouldBe("TW");
            StringHelper.NormalizeCode(null).ShouldBe(string.Empty);
        }

        /// <summary>
        /// 列舉字面比對不分大小寫，null 回 false
        /// </summary>
        [Fact]
        public void StringHelper_EqualsEnum()
        {
            StringHelper.EqualsEnum("REVERSING", ERSConsts.CashCarryDetailStatusEnum.Reversing).ShouldBeTrue();
            StringHelper.EqualsEnum("Reversed", ERSConsts.CashCarryDetailStatusEnum.Reversing).ShouldBeFalse();
            StringHelper.EqualsEnum(null, ERSConsts.CashCarryDetailStatusEnum.Posted).ShouldBeFalse();
        }

        /// <summary>
        /// 欄寬檢核：屬性名稱不分大小寫、null 略過、找不到屬性略過
        /// </summary>
        [Fact]
        public void FieldLengthHelper_FindExceeded()
        {
            ArCashCarrydetail detail = new ArCashCarrydetail { Item = 1000, Asinmnt = new string('A', 19), LineText = null };
            Dictionary<string, int> limits = new()
            {
                { "Item", 3 },
                { "asinmnt", 18 },
                { "LineText", 50 },
                { "NotExists", 1 },
            };

            List<string> keys = FieldLengthHelper.FindExceeded(detail, limits).Select(e => e.Key).ToList();

            keys.ShouldBe(new[] { "Item", "asinmnt" });
        }
    }
}
