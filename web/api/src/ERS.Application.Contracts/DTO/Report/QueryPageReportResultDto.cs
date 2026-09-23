using System.Collections.Generic;

namespace ERS.Application.Contracts.DTO.Report
{
    public class QueryPageReportResultDto
    {
        public List<ReportDto> records { get; set; } = new List<ReportDto>();
        public List<string> scenarioTypeOptions { get; set; } = new List<string>();
    }
}
