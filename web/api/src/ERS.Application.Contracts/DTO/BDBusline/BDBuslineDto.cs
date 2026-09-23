
namespace ERS.DTO.BDAccount
{
    public class BDBuslineDto
    {
        /// <summary>
        /// 路線id
        /// </summary>
        public string? BuslineId { get; set; }

        /// <summary>
        /// 目的類型-上班:N;下班:F;加班:O;公文傳遞:D;接駁:R
        /// </summary>
        public string? type { get; set; }

        /// <summary>
        /// 路線代號
        /// </summary>
        public string? LineId { get; set; }

        /// <summary>
        /// 路線名稱
        /// </summary>
        public string? LineName { get; set; }
    }
}