using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;

namespace ERS.DomainServices
{
    public class SDCustomerDomainService : ISDCustomerDomainService
    {
        private readonly ISDCustomerRepository _SDCustomerRepository;

        public SDCustomerDomainService(ISDCustomerRepository SDCustomerRepository)
        {
            _SDCustomerRepository = SDCustomerRepository;
        }

        public async Task SDCustomerSync()
        {
            await _SDCustomerRepository.SyncSDCustomerMaster();
        }
        
    }
}