using System.Threading.Tasks;
using ERS.DTO.Finreview;
using Xunit;

namespace ERS.Services
{
    public class FinReviewServiceTest : ERSApplicationTestBase
    {
        private IFinReviewService _FinReviewService;
        public FinReviewServiceTest()
        {
            _FinReviewService = GetRequiredService<IFinReviewService>();
        }

    }
}
