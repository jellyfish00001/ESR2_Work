using Abp.Timing.Timezone;
using ERS.Dapper;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class AutoNoRepository : EfCoreRepository<ERSDbContext, EAutono, Guid>, IAutoNoRepository
    {
        private ILogger<AutoNoRepository> _logger;
        private IDapperFactory _DapperFactory;
        private IBDFormRepository _IBDFormRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AutoNoRepository(
            IDbContextProvider<ERSDbContext> dbContextProvider, 
            ILogger<AutoNoRepository> logger,
            IDapperFactory DapperFactory, 
            IBDFormRepository iBDFormRepository,
            IHttpContextAccessor httpContextAccessor // 新增
            ) : base(dbContextProvider)
        {
            _logger = logger;
            _DapperFactory = DapperFactory;
            _IBDFormRepository = iBDFormRepository;
            _httpContextAccessor = httpContextAccessor; // 新增
        }
        public async Task<string> CreateCash1No() => await CreateRNo("CASH_1");
        public async Task<string> CreateCash2No() => await CreateRNo("CASH_2");
        public async Task<string> CreateCash3No() => await CreateRNo("CASH_3");
        public async Task<string> CreateCash3ANo() => await CreateRNo("CASH_3A");
        public async Task<string> CreateCash4No() => await CreateRNo("CASH_4");
        public async Task<string> CreateCash5No() => await CreateRNo("CASH_5");
        public async Task<string> CreateCashXNo() => await CreateRNo("CASH_X");
        public async Task<string> CreateAccountNo() => await CreateRNo("Account");
        public async Task<string> CreatePaymentNo() => await CreateRNo("CASH_P");
        public async Task<string> CreateCash6No() => await CreateRNo("CASH_6");

        public async Task<string> CreateCash1RNo() => await CreateRNo("CASH_1");
        public async Task<string> CreateCashUberRNo() => await CreateUberRNo("CASH_UBER");

        public async Task<string> CreateArRno() => await CreatePaymentSlipNo();

        /// <summary>
        /// 繳款入賬編號（payment_slip_seq 左補 0 至 7 碼）
        /// </summary>
        public async Task<string> CreateArCarryNo()
        {
            var dapper = _DapperFactory.CreateConnection();
            long seqNo = (await dapper.QueryAsync<long>("SELECT nextval('payment_slip_seq')")).FirstOrDefault();
            if (seqNo <= 0)
            {
                throw new Exception("Generate ar carry no failed.");
            }

            return seqNo.ToString("D" + ERSConsts.ArCashCarry.CarryNoLength, CultureInfo.InvariantCulture);
        }

        async Task<EAutono> GetData(string form_code)
        {
            string today = DateTime.Now.ToString("yyyyMMdd");
            return await (await GetDbSetAsync()).Where(b => b.formcode == form_code && b.date == today).FirstOrDefaultAsync();
        }

        async Task<string> CreateRNo(string form_code)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var timezone = httpContext?.Request?.Headers["Timezone"].FirstOrDefault();
            if (string.IsNullOrEmpty(timezone))
            {
                timezone = "0"; // 默认时区偏移量为0
            }
            // 直接以 double 解析（支援小數），若失敗再嘗試 HH:mm 格式
            double offsetHours = 0.0;
            if (!string.IsNullOrEmpty(timezone))
            {
                string tz = timezone.Trim();

                // 先嘗試直接轉為 double（支援 +5.5, 5.5, -3）
                if (!double.TryParse(tz, NumberStyles.Float, CultureInfo.InvariantCulture, out offsetHours))
                {
                    // 若失敗，嘗試匹配時:分格式 (含正負號)，例如 +05:30 或 05:30
                    var mTime = Regex.Match(tz, @"([+-]?)(\d{1,2}):(\d{1,2})");
                    if (mTime.Success)
                    {
                        int h = int.Parse(mTime.Groups[2].Value, CultureInfo.InvariantCulture);
                        int m = int.Parse(mTime.Groups[3].Value, CultureInfo.InvariantCulture);
                        int sign = mTime.Groups[1].Value == "-" ? -1 : 1;
                        offsetHours = sign * (h + m / 60.0);
                    }
                    else
                    {
                        _logger.LogWarning("Invalid Timezone header value '{TimezoneHeader}', defaulting to 0.", timezone);
                        offsetHours = 0.0;
                    }
                }
            }
            DateTime utcNow = DateTime.UtcNow;
            DateTime targetTime = utcNow.AddHours(offsetHours);
            string today = targetTime.ToString("yyMMdd");

            string rnoHead = "";
            string rno = "";
            BDForm bDForm = (await _IBDFormRepository.WithDetailsAsync()).Where(x => x.FormCode == form_code).FirstOrDefault();
            if (bDForm != null)
            {
                rnoHead = bDForm.NoFormat.Replace("YYMMDDXXXX", "") + today;
            }
            try
            {
                DapperHelper dapper = _DapperFactory.CreateConnection();
                var no = (await dapper.QueryAsync<int>($"SELECT nextval('rno_seq') as no")).FirstOrDefault();
                if (no <= 0)
                    throw new Exception("require request no error!!!");
                rno = rnoHead + no.ToString("D5");

                _logger.LogInformation("产生单号: {No}", rno);
                return rno;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        async Task<string> CreateUberRNo(string form_code)
        {
            string today = DateTime.Now.ToString("yyMMdd");
            string rnoHead = "U" + today;
            string key = $"{form_code}_{DateTime.Now.ToString("yyyyMMdd")}";
            string rno = "";
            DapperHelper dapper = _DapperFactory.CreateConnection();
            var no = (await dapper.QueryAsync<int>($"SELECT nextval('uber_rno_seq') as no")).FirstOrDefault();
            if (no <= 0)
                throw new Exception("require request no error!!!");
            rno = rnoHead + no.ToString("D5");

            _logger.LogInformation("产生单号: {No}", rno);
            return rno;
        }

        async Task<string> CreatePaymentSlipNo()
        {
            var dapper = _DapperFactory.CreateConnection();

            var seqNo = (await dapper.QueryAsync<long>(
                "SELECT nextval('payment_slip_seq')"
            )).FirstOrDefault();

            if (seqNo <= 0)
                throw new Exception("Generate payment slip no failed.");

            var rno = $"{DateTime.Now:yyyyMMdd}{seqNo:D7}";

            _logger.LogInformation("產生付款單號: {Rno}", rno);

            return rno;
        }
    }
}
