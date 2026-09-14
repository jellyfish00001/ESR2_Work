using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.PapreSign;
using Xunit;

namespace ERS.Application.Tests.Services
{
    public class EFormPaperServiceTest : ERSApplicationTestBase
    {
        private IPaperService _PaperService;
        private Request<PaperQueryDto> request = new Request<PaperQueryDto>()
        {
            data = new PaperQueryDto()
            {
                emplid = ""
            }
        };
        public EFormPaperServiceTest()
        {

            _PaperService = GetRequiredService<IPaperService>();
        }

        [Theory(DisplayName = "根据单号查询纸本单")]
        [InlineData("E22081000998")]
        public async Task queryPaperTest(string rno)
        {
            //Act
            var result = await _PaperService.queryPaper(rno);
            //Assert
            Assert.NotNull(result);
        }


    }
}
