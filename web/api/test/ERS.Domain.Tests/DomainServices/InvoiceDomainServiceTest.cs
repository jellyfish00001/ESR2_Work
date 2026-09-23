﻿using ERS.Domain.IDomainServices;

namespace ERS.DomainServices
{
    public class InvoiceDomainServiceTest : ERSDomainTestBase
    {
        private IInvoiceDomainService _InvoiceDomainService;

        public InvoiceDomainServiceTest()
        {
            _InvoiceDomainService = GetRequiredService<IInvoiceDomainService>();
        }

    }
}
