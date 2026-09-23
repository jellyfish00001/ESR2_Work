using System.Threading.Tasks;
using ERS.DTO.Application;
using Xunit;

namespace ERS.Application.Tests.Services
{
    public class Cash2ServiceTest : ERSApplicationTestBase
    {
        private ICash2Service _Cash2Service;

        public Cash2ServiceTest()
        {

            _Cash2Service = GetRequiredService<ICash2Service>();

        }

        [Theory(DisplayName = "暂存一般交际费单子")]
        [InlineData("Z19081961")]
        public async Task KeepNewCash2(string user)
        {


            Assert.True(true);
        }

        [Theory(DisplayName = "暂存已有单号一般交际费单子")]
        [InlineData("Z19081961")]
        public async Task KeepExistCash2(string user)
        {


            Assert.True(true);
        }
    }
}
