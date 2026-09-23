


using Analysis_Document.Models;
using Microsoft.AspNetCore.Mvc;

namespace azure_ocr_api.src.Analysis_Document.Services
{
    public interface IClientService
    {
        Task<IActionResult > GenClientIdAsync(RequestClientId requestClientId);
        Task<IActionResult> GetClientIdAsync(RequestClientId requestClientId);
    }
}