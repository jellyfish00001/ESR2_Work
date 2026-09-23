using System.IO;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IMinioDomainService : IDomainService
    {
        Task<string> PutObjectAsync(string rno, string filename, Stream data, string contentType, string area, string company);
        Task<string> PutInvoiceAsync(string invno, string filename, Stream data, string contentType, string area);
        Task<string> PutOcrAsync(string modelId, string filename, Stream data, string contentType, string area);
        Task<string> PutHelpAsync(string filename, Stream data, string contentType, string area);
        Task<string> PutPaymentSopAsync(string company, string userId, string filename, Stream data, string contentType, string area);
        Task RemoveObjectAsync(string objectName, string area);
        Task<string> CopyInvoiceAsync(string rno, string srcObjectName, string invno, string area, string company);
        Task<string> CopyRnoFileAsync(string rno, string srcObjectName, string area, string company);
        Task<string> GetMinioArea(string userId, string company = null);

        // uber 月結
        Task<string> UberPutObjectAsync(string company, string billType, string filename, Stream data, string contentType, string area);

        // 繳款
        Task<string> PutArObjectAsync(string rno, string filename, Stream data, string contentType, string area, string company, string carpeta);
    }
}
