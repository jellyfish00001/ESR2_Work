using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.Finreview
{
    public interface IFinReviewService
    {
        Task<Result<IList<FinSignerDto>>> GetAllFin(string user, string company);
        Task<Result<bool>> IsAccountantOrNot(string user);
    }
}
