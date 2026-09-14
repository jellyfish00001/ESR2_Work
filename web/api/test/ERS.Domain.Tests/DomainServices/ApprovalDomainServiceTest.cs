﻿using ERS.Entities;
using ERS.IDomainServices;
using ERS.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ERS.DomainServices
{
    public class ApprovalDomainServiceTest : ERSDomainTestBase
    {
        private IApprovalDomainService _ApprovalDomainService;

        public ApprovalDomainServiceTest()
        {
            _ApprovalDomainService = GetRequiredService<IApprovalDomainService>();
        }




        [Theory(DisplayName = "添加收款人")]
        [InlineData("Z19081961", "Z19081962")]
        public void AddPayeeSign(string cuser, string payeeid)
        {
            Signs data = _ApprovalDomainService.AddPayeeSign(cuser, payeeid);
            Assert.NotNull(data);
        }

        [Fact(DisplayName = "费用情景加签（前）")]
        public async Task AddCostSignBefore()
        {
            CashHead list = new()
            {
                formcode = "CASH_2",
                company = "WZS",
                CashDetailList = new List<CashDetail>() { new CashDetail() { expcode = "EXP10" } }
            };

            IList<Signs> data = await _ApprovalDomainService.AddCostSignBefore(list);
            Assert.True(data.Count > 0);
        }



        [Fact(DisplayName = "财务加签")]
        public async Task AddFinanceSign()
        {
            CashHead list = new()
            {
                formcode = "CASH_2",
                company = "WZS",
                cuser = "Z19081961",
                CashDetailList = new List<CashDetail>() { new CashDetail() { baseamt = 10000, deptid = "JML121" } }
            };
            IList<Signs> data = await _ApprovalDomainService.AddFinanceSign(list, true);
            Assert.True(data.Count > 0);
        }
    }
}

