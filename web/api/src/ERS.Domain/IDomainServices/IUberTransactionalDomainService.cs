using ERS.DTO.Application;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.UberFare
{
    public interface IUberTransactionalDomainService
    {
        Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional(Request<QueryUberTransactionalDto> request);

        Task<XSSFWorkbook> DownloadUberTransactional(Request<QueryUberTransactionalDto> request);

        Task<Result<UberApplicationDto>> GetQueryApplications(string rno);

        Task<Result<string>> Submit(CashUberHeadDto cashUberHeadDto);
    }
}
