using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprover;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class ArApproverDomainService : CommonDomainService, IArApproverDomainService
    {
        private readonly IArApproverRepository _arApproverRepository;
        private readonly IObjectMapper _objectMapper;

        public ArApproverDomainService(
            IArApproverRepository arApproverRepository,
            IObjectMapper objectMapper)
        {
            _arApproverRepository = arApproverRepository;
            _objectMapper = objectMapper;
        }

        public async Task<Result<List<ArApproverDto>>> GetPageArApprover(Request<ArApproverParamDto> request)
        {
            var result = new Result<List<ArApproverDto>> { data = new List<ArApproverDto>() };

            try
            {
                if (request == null || request.data == null)
                {
                    return ResultHelper.Error(result, L["IllegalRequest"]);
                }

                var query = (await _arApproverRepository.GetQueryByConditionAsync(request.data))
                    .OrderBy(w => w.company)
                    .ThenBy(w => w.step_name)
                    .ThenBy(w => w.approver_emplid)
                    .ToList();

                var mapped = _objectMapper.Map<List<ArApprover>, List<ArApproverDto>>(query);
                var pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                var pageSize = request.pageSize > 0 ? request.pageSize : 10;
                var pageData = mapped.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

                return ResultHelper.Success(pageData, L["Success"], mapped.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId)
        {
            var result = new Result<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(request?.company))
                {
                    return ResultHelper.Error(result, L["CompanyCodeEmpty"]);
                }

                if (string.IsNullOrWhiteSpace(request.approver_emplid))
                {
                    return ResultHelper.Error(result, L["ApproverEmpty"]);
                }

                if (string.IsNullOrWhiteSpace(request.category) || string.IsNullOrWhiteSpace(request.step_name) || string.IsNullOrWhiteSpace(request.signlevel))
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                var exists = await _arApproverRepository.ExistsAsync(request.company, request.approver_emplid, request.step_name);

                if (exists)
                {
                    return ResultHelper.Error(result, L["DataAlreadyExists"]);
                }

                var entity = _objectMapper.Map<ArApproverParamDto, ArApprover>(request);
                entity.cuser = userId;
                entity.muser = userId;
                entity.cdate = DateTime.Now;
                entity.mdate = DateTime.Now;
                await _arApproverRepository.InsertAsync(entity);

                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> EditArApprover(ArApproverParamDto request, string userId)
        {
            var result = new Result<string>();

            try
            {
                if (request == null)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                var entity = request.Id.HasValue
                    ? await _arApproverRepository.GetAsync(request.Id.Value)
                    : await _arApproverRepository.GetByKeyAsync(request.company, request.approver_emplid, request.step_name);

                if (entity == null)
                {
                    return ResultHelper.Error(result, L["DataNotFound"]);
                }

                entity.company = request.company;
                entity.plant = request.plant;
                entity.approver_emplid = request.approver_emplid;
                entity.approver_name = request.approver_name;
                entity.category = request.category;
                entity.step_name = request.step_name;
                entity.signlevel = request.signlevel;
                entity.muser = userId;
                entity.mdate = DateTime.Now;

                await _arApproverRepository.UpdateAsync(entity);
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> DeleteArApprover(ArApproverParamDto request)
        {
            var result = new Result<string>();

            try
            {
                if (request == null)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                var entity = request.Id.HasValue
                    ? await _arApproverRepository.GetAsync(request.Id.Value)
                    : await _arApproverRepository.GetByKeyAsync(request.company, request.approver_emplid, request.step_name);

                if (entity == null)
                {
                    return ResultHelper.Error(result, L["DataNotFound"]);
                }

                await _arApproverRepository.DeleteAsync(entity);
                return ResultHelper.Success(result.data, L["DeleteSuccess"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }
    }
}
