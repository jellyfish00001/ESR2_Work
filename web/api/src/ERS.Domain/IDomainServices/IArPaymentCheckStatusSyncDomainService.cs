namespace ERS.IDomainServices;

using Abp.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IArPaymentCheckStatusSyncDomainService : IDomainService
{
    Task UpdateCheckStatus();
    Task CheckPaymentStatus();
}
