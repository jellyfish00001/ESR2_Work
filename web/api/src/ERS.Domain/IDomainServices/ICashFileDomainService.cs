using ERS.DTO;
using ERS.DTO.CashFile;
using ERS.DTO.Application;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.Domain.IDomainServices
{
    public interface ICashFileDomainService : IDomainService
    {
        Task<Result<List<CashFileDto>>> GetQuery(string rno);
        Task<Result<string>> Update(Request<UpdateFileRequestDto> request, string user);
        Task<bool> isDeanWay(string rno);
        Task<Result<string>> SupplementFile(IFormFile file, string rno, string user);
        Task<byte[]> DownloadFileAsync(string fileUrl);
        Task<Result<string>> UploadFile(IFormCollection formCollection, string rno, string user);
    }
}