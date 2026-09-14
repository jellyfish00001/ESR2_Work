using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using Analysis_Document.Models;
using Analysis_Document.Utilities;
using azure_ocr_api.src.Analysis_Document.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/**
 * DocumentHandleController handles HTTP requests related to document processing.
 * It provides endpoints for retrieving file information, ERS results, and file base64 strings.
 * 壓測時使用
 */
namespace Analysis_Document.Controllers
{
    [ApiController]
    [Route("docapi/")]
    public class DocumentHandleController : ControllerBase
    {
        private readonly IDoucmentHandle _documentHandle;
        public DocumentHandleController(IDoucmentHandle documentHandle)
        {
            _documentHandle = documentHandle;
        }

        [HttpPost("getfileinfo")]
        [Authorize]
        public async Task<ActionResult<OutFileInfo>> GetOutFileInfoAsync([FromBody] InFileInfo inFileInfo, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return (await _documentHandle.GetOutFileInfo(inFileInfo, file));
        }

        [HttpGet("getersresult")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ErsResult>>> GetErsResult()
        {
            var userClaim = HttpContext.User.FindFirst(ClaimTypes.Name);
            if (userClaim == null)
            {
                return Unauthorized("User identifier not found.");
            }
            var userId = userClaim.Value;
            // Console.WriteLine("userid:"+userId);
            return await _documentHandle.GetErsResult();
        }

        [HttpGet("getfilebase")]
        [Authorize]
        public async Task<IActionResult> GetFileBase(string minioPath)
        {
            var result = await _documentHandle.GetFileBase(minioPath);
            Console.WriteLine(Ok(result));
            return Ok(result);
        }

    }
}