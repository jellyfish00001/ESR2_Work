using System.Collections.Generic;

namespace ERS.DTO.CashCarryDetail
{
    public class CashCarryDto
    {
        // 入賬清單流水號
        public string CarryNo { get; set; }

        // 入賬會計 Name
        public string Acctant { get; set; }

        // 公司別
        public string CompanyCode { get; set; }

        // 銀行別
        public string Bank { get; set; }

        // 傳票是否可用 ( Y / N)
        public string Stat { get; set; }

        // 關聯單據 rno 編號
        public string Reference { get; set; }

        // 本位幣別
        public string BaseCurr { get; set; }

        // 匯率
        public decimal? Rate { get; set; }

        // 報銷單號
        public string Rno { get; set; }

        // 入賬狀態
        public string PostStatus { get; set; }

        // 傳票號碼
        public string DocNo { get; set; }

        // 金额
        public decimal? Actamt { get; set; }

        // SAP 有無拋送
        public bool SapStatus { get; set; } = false;
        public string Apid { get; set; }

        public string SysNo { get; set; }
        public bool isDeanWay { get; set; }
        public List<CashCarryDetailDto> cashCarryDetailDtos { get; set; }

        //2026/03/10新CR,添加栏位
        //单据类型
        public string formname { get; set; }
        //申请人姓名
        public string cname { get; set; }
        //申请人工号
        public string cuser { get; set; }
        // 報銷情景
        public string scenarioTypeName { get; set; }
        //会计签核时间
        public string? signtime { get; set; }
        //单据状态
        public string? formStatus { get; set; }
        //签核步骤
        public string? stepName { get; set; }

    }
}
