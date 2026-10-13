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
    /// <summary>
    /// 繳款簽核人員維護（ar_approver）
    /// </summary>
    public class ArApproverDomainService : CommonDomainService, IArApproverDomainService
    {
        private readonly IArApproverRepository _arApproverRepository;
        private readonly IObjectMapper _objectMapper;

        /// <summary>
        /// 建構子
        /// </summary>
        public ArApproverDomainService(
            IArApproverRepository arApproverRepository,
            IObjectMapper objectMapper)
        {
            _arApproverRepository = arApproverRepository;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 分頁查詢簽核人員
        /// </summary>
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

        /// <summary>
        /// 新增簽核人員
        /// </summary>
        public async Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId)
        {
            var result = new Result<string>();

            try
            {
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

        /// <summary>
        /// 編輯簽核人員（依 Id 或 公司／工號／步驟定位）
        /// </summary>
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

        /// <summary>
        /// 依 Id 清單刪除簽核人員
        /// </summary>
        public async Task<Result<string>> DeleteArApprover(List<string> request)
        {
            var result = new Result<string>();

            try
            {
                if (request == null)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                var entity = await _arApproverRepository.GetByIdAsync(request);

                await _arApproverRepository.DeleteManyAsync(entity);
                return ResultHelper.Success(result.data, L["DeleteSuccess"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }
    }
}
