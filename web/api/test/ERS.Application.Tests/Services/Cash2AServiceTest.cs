﻿using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.DTO;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace ERS.Application.Tests.Services
{
    public class Cash201ServiceTest : ERSApplicationTestBase
    {
        private ICash2AService _Cash2AService;

        public Cash201ServiceTest()
        {

            _Cash2AService = GetRequiredService<ICash2AService>();

        }

        [Theory(DisplayName = "暂存一般交际费单子")]
        [InlineData("Z19081961")]
        public async Task KeepNewCash2(string user)
        {


            Assert.True(true);
        }

        [Theory(DisplayName = "判断单据送单人是否为同一人")]
        [InlineData("Z21032798")]
        public async Task CuserCash2(string user)
        {
            Dictionary<string, Microsoft.Extensions.Primitives.StringValues> dictionary = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
            FormFileCollection filesForm = new FormFileCollection();
            dictionary.Add("head", "{\"rno\":\"E22080500004\",\"cname\":\"xing\",\"deptid\":\"JML121\",\"ext\":\"8899\",\"company\":\"WZS\",\"projectcode\":null,\"currency\":\"RMB\",\"amount\":\"45,645\",\"payeeId\":\"Z19081961\",\"payeename\":\"xing\"}");
            dictionary.Add("detail", "[{\"seq\":1,\"rdate\":\"2022/08/06\",\"deptid\":\"JML120\",\"currency\":\"RMB\",\"amount1\":45645,\"baseamt\":45645,\"rate\":1,\"object\":\"aaa\",\"hospdate\":\"2022/08/06\",\"keep\":\"a\",\"remarks\":\"a\",\"basecurr\":\"RMB\",\"amount2\":8849.56}]");
            dictionary.Add("file", "[{\"seq\":1,\"item\":1,\"filetype\":\"image/jpeg\",\"filename\":\"123.jpg\",\"ishead\":\"N\",\"key\":\"1\"}]");
            dictionary.Add("inv", "[{\"seq\":1,\"item\":1,\"invcode\":\"144002101520\",\"invno\":\"00368555\",\"amount\":8849.56,\"taxloss\":2500,\"curr\":\"RMB\",\"undertaker\":\"company\",\"invdate\":\"2021-06-24T00:00:00\",\"taxamount\":1150.44,\"oamount\":10000,\"invstat\":\"N\",\"abnormalamount\":0,\"paymentName\":\"纬创资通（中山）有限公司\",\"paymentNo\":\"914420007076361689\",\"collectionName\":\"中山市驴鼎餐厅\",\"collectionNo\":\"92442000MA52DXGR1R\",\"expdesc\":\"銷售方地址電話有繁體字\",\"expcode\":\"提示：發票：00368555(發票號碼) 銷售方地址電話有繁體字 請重開發票 稅金損失：2500.00\",\"invdesc\":\"144002101520&00368555&8849.56&1150.44&10000.00&N\",\"reason\":null,\"abnormal\":\"N\"}]");
            dictionary.Add("amount", "{\"currency\":\"RMB\",\"amount\":\"45,645\",\"actamt\":\"45,645\"}");
            IFormCollection data = new FormCollection(dictionary, filesForm);

            Result<CashResult> result = await _Cash2AService.Keep(data, user, "");

            Assert.True(result.status == 2);
        }

        [Theory(DisplayName = "判断单据是否在签核中")]
        [InlineData("")]
        public async Task SignedCash2(string user)
        {
            Dictionary<string, Microsoft.Extensions.Primitives.StringValues> dictionary = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
            FormFileCollection filesForm = new FormFileCollection();
            dictionary.Add("head", "{\"rno\":\"E22081000002\",\"cname\":\"xing\",\"deptid\":\"JML121\",\"ext\":\"8899\",\"company\":\"WZS\",\"projectcode\":null,\"currency\":\"RMB\",\"amount\":\"45,645\",\"payeeId\":\"Z19081961\",\"payeename\":\"xing\"}");
            dictionary.Add("detail", "[{\"seq\":1,\"rdate\":\"2022/08/06\",\"deptid\":\"JML120\",\"currency\":\"RMB\",\"amount1\":45645,\"baseamt\":45645,\"rate\":1,\"object\":\"aaa\",\"hospdate\":\"2022/08/06\",\"keep\":\"a\",\"remarks\":\"a\",\"basecurr\":\"RMB\",\"amount2\":8849.56}]");
            dictionary.Add("file", "[{\"seq\":1,\"item\":1,\"filetype\":\"image/jpeg\",\"filename\":\"123.jpg\",\"ishead\":\"N\",\"key\":\"1\"}]");
            dictionary.Add("inv", "[{\"seq\":1,\"item\":1,\"invcode\":\"144002101520\",\"invno\":\"00368555\",\"amount\":8849.56,\"taxloss\":2500,\"curr\":\"RMB\",\"undertaker\":\"company\",\"invdate\":\"2021-06-24T00:00:00\",\"taxamount\":1150.44,\"oamount\":10000,\"invstat\":\"N\",\"abnormalamount\":0,\"paymentName\":\"纬创资通（中山）有限公司\",\"paymentNo\":\"914420007076361689\",\"collectionName\":\"中山市驴鼎餐厅\",\"collectionNo\":\"92442000MA52DXGR1R\",\"expdesc\":\"銷售方地址電話有繁體字\",\"expcode\":\"提示：發票：00368555(發票號碼) 銷售方地址電話有繁體字 請重開發票 稅金損失：2500.00\",\"invdesc\":\"144002101520&00368555&8849.56&1150.44&10000.00&N\",\"reason\":null,\"abnormal\":\"N\"}]");
            dictionary.Add("amount", "{\"currency\":\"RMB\",\"amount\":\"45,645\",\"actamt\":\"45,645\"}"); ;
            IFormCollection data = new FormCollection(dictionary, filesForm);

            Result<CashResult> result = await _Cash2AService.Keep(data, user, "");
            Assert.True(result.status == 2);
        }








    }
}
