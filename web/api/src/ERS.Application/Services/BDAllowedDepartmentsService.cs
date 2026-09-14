using ERS.DTO;
using ERS.DTO.BDAllowedDepartments;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class BDAllowedDepartmentsService : ApplicationService, IBDAllowedDepartmentsService
    {
        private IBDAllowedDepartmentDomainService _BDAllowedDepartmentDomainService;
        public BDAllowedDepartmentsService(IBDAllowedDepartmentDomainService BDAllowedDepartmentDomainService)
        {
            _BDAllowedDepartmentDomainService = BDAllowedDepartmentDomainService;
        }

        public async Task<Result<List<QueryBDAllowedDepartmentsDto>>> GetBDAllowedDepartments(Request<QueryBDAllowedDepartmentsDto> request)
        {
            return await _BDAllowedDepartmentDomainService.GetPageBDAllowedDepartments(request);
        }

        public async Task<Result<string>> AddBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId)
        {
            return await _BDAllowedDepartmentDomainService.AddBDAllowedDepartment(request, userId);
        }

        public async Task<Result<string>> EditBDAllowedDepartment(QueryBDAllowedDepartmentsDto request, string userId)
        {
            return await _BDAllowedDepartmentDomainService.EditBDAllowedDepartment(request, userId);
        }

        public async Task<Result<string>> DeleteBDAllowedDepartment(List<Guid?> Ids)
        {
            return await _BDAllowedDepartmentDomainService.DeleteBDAllowedDepartment(Ids);
        }

        public async Task<byte[]> GetBDAllowedDepartmentExcelTemp()
        {
            return await _BDAllowedDepartmentDomainService.GetBDAllowedDepartmentExcelTemp();
        }

        public async Task<byte[]> GetBDAllowedDepartmentExcelData(Request<QueryBDAllowedDepartmentsDto> request)
        {
            return await _BDAllowedDepartmentDomainService.GetBDAllowedDepartmentExcelData(request);
        }

        public async Task<Result<string>> BatchUploadBDAllowedDepartment(IFormFile excelFile, string userId)
        {
            return await _BDAllowedDepartmentDomainService.BatchUploadBDAllowedDepartment(excelFile, userId);
        }
    }
}