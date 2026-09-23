using System.Collections.Generic;

namespace ERS.DTO.CashCarryDetail
{
    public class RequestCashCarryDetailDto
    {
        public string Rno { get; set; }
        public List<CashCarryDetailDto> FormCollection { get; set; }
    }
}