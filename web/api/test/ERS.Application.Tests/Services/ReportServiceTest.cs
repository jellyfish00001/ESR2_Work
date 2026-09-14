using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using ERS.Application.Contracts.DTO.Report;
using ERS.DTO;
using ERS.DTO.Report;

namespace ERS.Application.Tests.Services
{
    public class ReportServiceTest : ERSApplicationTestBase
    {
        private IReportService _reportService;
        private Request<ReportQueryDto> request = new Request<ReportQueryDto>()
        {
            data = new ReportQueryDto()
            {
                startdate = null,
                enddate = null,
                rno = "",
                cemplid = "",
                status = new List<string>(),
                category = new List<string>(),
                formcode = new List<string>(),
                company = new List<string>()
            }
        };

        private Request<AdvOffsetQueryDto> advrequest = new Request<AdvOffsetQueryDto>()
        {
            data = new AdvOffsetQueryDto()
            {
                rno = null,
                cuser = null,
                status = null,
                company = new List<string>()
            }
        };

        public ReportServiceTest()
        {
            _reportService = GetRequiredService<IReportService>();
        }

        [Fact(DisplayName = "報表查詢")]
        public async Task Get_Reportdetails()
        {
            var result = await _reportService.GetQueryPageReport(request, "8","");
            Assert.NotNull(result);
        }

        [Fact(DisplayName = "按开始日期查詢")]
        public async Task Get_ReportdetailsBySdate()
        {
            request.data.startdate = Convert.ToDateTime("2021/08/10");
            var result = await _reportService.GetQueryPageReport(request, "8", "");
            Assert.NotNull(result);
        }

        [Fact(DisplayName = "按结束日期查詢")]
        public async Task Get_ReportdetailsByEdate()
        {
            request.data.enddate = Convert.ToDateTime("2022/08/12");
            var result = await _reportService.GetQueryPageReport(request, "8", "");
            Assert.NotNull(result);
        }

        [Fact(DisplayName = "按申請單號查詢")]
        public async Task Get_ReportdetailsByRno()
        {
            request.data.rno = "E22081000001";
            var result = await _reportService.GetQueryPageReport(request, "8", "");
            Assert.NotNull(result);
        }

        [Fact(DisplayName = "按申請人工號查詢")]
        public async Task Get_ReportdetailsByCemplid()
        {
            request.data.cemplid = "Z21036528";
            var result = await _reportService.GetQueryPageReport(request, "8", "");
            Assert.False(result.data !=null);
        }




    }
}
