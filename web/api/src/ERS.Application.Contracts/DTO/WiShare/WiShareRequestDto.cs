using System.Collections.Generic;

namespace ERS.DTO
{
    public class WiShareRequestDto
    {
        public string companyCode { get; set; }
        public string refid { get; set; }
        public List<FileData> data { get; set; }
    }

    public class FileData
    {
        public string fileType { get; set; }
        public string invoiceNo { get; set; }
        public string invoiceDate { get; set; }
        public int seq { get; set; }
        public string fileName { get; set; }
        public string fileUrl { get; set; }
    }
}