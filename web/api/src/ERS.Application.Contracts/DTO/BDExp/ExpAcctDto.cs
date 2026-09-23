using System;

namespace ERS.DTO
{
    public class ExpAcctDto
    {
        public string expcode { get; set; }
        /// <summary>費用類別</summary>
        public string expname { get; set; }
        /// <summary>報銷情景</summary>
        public string senarioname { get; set; }
        /// <summary>報銷情景 id</summary>
        public Guid? senarioid { get; set; }
        public string acctcode { get; set; }
        public string acctname { get; set; }
    }
}
