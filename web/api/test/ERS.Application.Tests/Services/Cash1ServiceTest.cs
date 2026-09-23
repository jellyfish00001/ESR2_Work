using ERS.DTO.Application;
using ERS.IRepositories;
using System.Threading.Tasks;
using Xunit;

namespace ERS.Services
{
    public class Cash1ServiceTest : ERSApplicationTestBase
    {
        private ICash1Service _Cash1Service;
        private IBDCarRepository _bdcarRepository;

        public Cash1ServiceTest()
        {
            _Cash1Service = GetRequiredService<ICash1Service>();
            _bdcarRepository = GetRequiredService<IBDCarRepository>();
        }

        [Theory(DisplayName = "根据公司别获取BDCar")]
        [InlineData("WZS")]
        public async Task GetBDCarByCompany(string company)
        {
            var Result = await _bdcarRepository.QueryBDCarByCompany(company);
            Assert.True(Result.Count > 0);
        }
    }
}
