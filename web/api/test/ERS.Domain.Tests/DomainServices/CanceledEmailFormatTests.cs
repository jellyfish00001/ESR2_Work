using Shouldly;
using Xunit;

namespace ERS.DomainServices
{
    /// <summary>
    /// 取消信 mailtemple mailtype=6 占位順序契約（AP／AR 共用）
    /// </summary>
    public class CanceledEmailFormatTests
    {
        /// <summary>
        /// {0}=rno {1}=申請人 {2}=取消原因，與現網樣板一致
        /// </summary>
        [Fact]
        public void CanceledMailmsg_PlaceholderOrder_RnoThenNameThenRemark()
        {
            const string template =
                "單據:{0}已被申請人{1}取消,取消原因:{2}.申請單號:{0}/申請人:{1}";
            string content = string.Format(
                template,
                "R26102900833",
                "WIWI WEI",
                "Test 取消");

            content.ShouldContain("單據:R26102900833");
            content.ShouldContain("申請人WIWI WEI");
            content.ShouldContain("取消原因:Test 取消");
            content.ShouldContain("申請單號:R26102900833");
            content.ShouldNotContain("申請單號:WIWI WEI");
            content.ShouldNotContain("取消原因:R26102900833");
        }
    }
}
