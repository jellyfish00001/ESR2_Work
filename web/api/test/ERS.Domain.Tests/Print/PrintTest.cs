﻿using ERS.IDomainServices;

namespace ERS.Print
{
    public class PrintTest : ERSDomainTestBase
    {
        private IPrintDomainService _printdomainService;

        public PrintTest()
        {
            _printdomainService = GetRequiredService<IPrintDomainService>();
        }





    }
}
