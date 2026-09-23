using System.Collections.Generic;

namespace ERS.DTO.Application
{
    public class UberApplicationDto
    {
        public CashUberHeadDto head { get; set; }
        public List<CashUberDetailDto> detail { get; set; }
    }
}
