using ERS.DTO.AppConfig;
using ERS.Entities;
using ERS.Localization;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using System.Threading.Tasks;
namespace ERS.Services.Config;
public class AppConfigService : CrudAppService<AppConfig, AppConfigDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateAppConfigDto>, IAppConfigService
{
    private IRepository<AppConfig, Guid> _repository;
    public AppConfigService(IRepository<AppConfig, Guid> repository) : base(repository)
    {
        _repository = repository;
        LocalizationResource = typeof(ERSResource);
    }
}
