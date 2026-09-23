﻿namespace ERS.DTO.CashCarryDetail
{
    public class CashCarryStatusDto
    {
        public string Rno { get; set; }
        public string Reference { get; set; }
        // 入賬狀態
        public string PostStatus { get; set; }
        public string ReverseReason { get; set; }
        public string ReverseDocno { get; set; }

    }

}
