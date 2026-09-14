using ERS.DTO.Application;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.CashFile
{
    public interface ICashFileService
    {
        Task<Result<List<CashFileDto>>> GetQuery(string rno);
        Task<Result<string>> update(Request<UpdateFileRequestDto>request, string user);
        Task<bool> isDeanWay(string rno);
        Task<Result<string>> SupplementFile(IFormFile file, string rno, string user);
        Task<Result<string>> UploadFile(IFormCollection formCollection, string rno, string user);
    }
}