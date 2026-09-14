using Analysis_Document.Models;
using Microsoft.AspNetCore.Mvc;
/**
 * IDocumentHandle interface defines the contract for document handling services.
  壓測時使用
 */
namespace Analysis_Document.Controllers
{
    public interface IDoucmentHandle
    {
        Task<OutFileInfo> GetOutFileInfo(InFileInfo inFileInfo, IFormFile file);
       Task<ActionResult<IEnumerable<ErsResult>>> GetErsResult();
       Task<string> GetFileBase(string minioPath);
    }
}