using System;
using System.Collections.Generic;

namespace ERS.DTO.UberFare
{
    public class UberMonthlyStatusDto
    {
        public string fileRno { get; set; }

        public string FileName { get; set; }

        public string monthly { get; set; }

        public string path { get; set; }
        public string status { get; set; }

        public string cuser { get; set; }

        public DateTime? cdate { get; set; }

        public string company { get; set; }

        public string url { get; set; }
    }

    public class UberMonthlyDto
    {
        public string fileRno { get; set; }
        public string rno { get; set; }
        public string tripId { get; set; }
        public string monthly { get; set; }
        public List<bool> status { get; set; }
        public List<string> program { get; set; }
        public List<string> signState { get; set; }
        public List<string> company { get; set; }
        public List<bool> isRecognized { get; set; }
    }
}
