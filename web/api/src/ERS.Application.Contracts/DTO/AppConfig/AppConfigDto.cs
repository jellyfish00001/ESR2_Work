using System;
using Volo.Abp.Application.Dtos;
namespace ERS.DTO.AppConfig;

public class AppConfigDto : AuditedEntityDto<Guid>
{

    public Guid Id { get; set; }
    public string key { get; set; }
    public string value { get; set; }
    public string company { get; set; }
}
