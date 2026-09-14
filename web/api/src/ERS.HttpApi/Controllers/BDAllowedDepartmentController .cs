using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.BDAllowedDepartments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif     
    [Route("api/[controller]")]

    public class BDAllowedDepartmentController : BaseController
    {
        private IBDAllowedDepartmentsService _BDAllowedDepartmentsService;

        public BDAllowedDepartmentController(IBDAllowedDepartmentsService BDAllowedDepartmentsService)
        {
            _BDAllowedDepartmentsService = BDAllowedDepartmentsService;
        }

        /// <summary>
        /// 限定部門
        /// </summary>
        [HttpPost("query")]
        [Permission("ers.BDAllowedDepartments.View")]
        public async Task<Result<List<QueryBDAllowedDepartmentsDto>>> GetBDAllowedDepartments([FromBody] Request<QueryBDAllowedDepartmentsDto> request)
        {
            return await _BDAllowedDepartmentsService.GetBDAllowedDepartments(request);
        }

        /// <summary>
        /// 限定部門添加
        /// </summary>
        [HttpPost()]
        [Permission("ers.BDAllowedDepartments.Add")]
        public async Task<Result<string>> AddBDAllowedDepartment([FromBody] QueryBDAllowedDepartmentsDto request)
        {
            return await _BDAllowedDepartmentsService.AddBDAllowedDepartment(request, this.userId);
        }

        /// <summary>
        /// 限定部門編輯
        /// </summary>
        [HttpPut()]
        [Permission("ers.BDAllowedDepartments.Edit")]
        public async Task<Result<string>> EditBDAllowedDepartment([FromBody] QueryBDAllowedDepartmentsDto request)
        {
            return await _BDAllowedDepartmentsService.EditBDAllowedDepartment(request, this.userId);
        }

        /// <summary>
        /// 限定部門刪除
        /// </summary>
        [HttpDelete()]
        [Permission("ers.BDAllowedDepartments.Delete")]
        public async Task<Result<string>> DeleteBDAllowedDepartment([FromBody] List<Guid?> Ids)
        {
            return await _BDAllowedDepartmentsService.DeleteBDAllowedDepartment(Ids);
        }

        // 下載Excel資料
        [HttpPost("download")]
        [Permission("ers.BDAllowedDepartments.Download")]
        public async Task<FileResult> DownloadBDAllowedDepartment([FromBody] Request<QueryBDAllowedDepartmentsDto> request)
        {
            byte[] data = await _BDAllowedDepartmentsService.GetBDAllowedDepartmentExcelData(request);
            return ExcelFile(data, "BDExpenseDept.xlsx");
        }

        // 下載上傳的版模
        [HttpPost("downloadTemp")]
        [Permission("ers.BDAllowedDepartments.Download")]
        public async Task<FileResult> DownloadBDExpenseDeptTemp()
        {
            byte[] data = await _BDAllowedDepartmentsService.GetBDAllowedDepartmentExcelTemp();
            return ExcelFile(data, "BDExpenseDept_Temp.xlsx");
        }

        // 批量上傳虛擬部門
        [HttpPost("upload")]
        public async Task<Result<string>> UploadBDAllowedDepartment(IFormFile excelFile)
        {
            return await _BDAllowedDepartmentsService.BatchUploadBDAllowedDepartment(excelFile, this.userId);
        }
    }
}
