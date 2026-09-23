using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.BDAllowedDepartments
{
    public interface IBDAllowedDepartmentsService
    {
        Task<Result<List<QueryBDAllowedDepartmentsDto>>> GetBDAllowedDepartments(Request<QueryBDAllowedDepartmentsDto> request);
        Task<Result<string>> AddBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId);
        Task<Result<string>> EditBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId);
        Task<Result<string>> DeleteBDAllowedDepartment(List<Guid?> Ids);
        Task<byte[]> GetBDAllowedDepartmentExcelTemp();
        Task<byte[]> GetBDAllowedDepartmentExcelData(Request<QueryBDAllowedDepartmentsDto> request);
        Task<Result<string>> BatchUploadBDAllowedDepartment(IFormFile excelFile, string userId);
    }
}