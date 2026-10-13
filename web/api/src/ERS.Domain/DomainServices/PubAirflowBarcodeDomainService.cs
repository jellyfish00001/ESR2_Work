using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;

namespace ERS.DomainServices
{
    public class PubAirflowBarcodeDomainService : IPubAirflowBarcodeDomainService
    {
        private readonly IPubAirflowBarcodeRepository _pubAirflowBarcodeRepository;

        public PubAirflowBarcodeDomainService(IPubAirflowBarcodeRepository pubAirflowBarcodeRepository)
        {
            _pubAirflowBarcodeRepository = pubAirflowBarcodeRepository;
        }

        public async Task PubBarcodeSync()
        {
            await _pubAirflowBarcodeRepository.SyncMobileBarcode();
        }
        
    }
}