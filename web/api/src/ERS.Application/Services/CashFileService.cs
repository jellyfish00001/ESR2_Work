using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.CashFile;
using ERS.DTO.Application;
using ERS.IDomainServices;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Application.Services
{
    public class CashFileService : ApplicationService, ICashFileService
    {
        private ICashFileDomainService _cashFileDomainService;
        public CashFileService(ICashFileDomainService cashFileDomainService, IMinioRepository minioRepository, IMinioDomainService minioDomainService)
        {
            _cashFileDomainService = cashFileDomainService;
        }

        public async Task<Result<List<CashFileDto>>> GetQuery(string rno)
        {
            return await _cashFileDomainService.GetQuery(rno);
        }

        public async Task<Result<string>> update(Request<UpdateFileRequestDto> request, string user)
        {
            return await _cashFileDomainService.Update(request, user);
        }
        public async Task<bool> isDeanWay(string rno)
        {
            return await _cashFileDomainService.isDeanWay(rno);
        }
        public async Task<Result<string>> SupplementFile(IFormFile file, string rno, string user)
        {
            return await _cashFileDomainService.SupplementFile(file,rno, user);
        }

        public async Task<Result<string>> UploadFile(IFormCollection formCollection, string rno, string user)
        {
            return await _cashFileDomainService.UploadFile(formCollection, rno, user);
        }
    }
}