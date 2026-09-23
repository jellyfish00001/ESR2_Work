namespace ERS.DTO.Application.CashX
{
    /// <summary>
    /// 薪資請款模板清單項目
    /// </summary>
    public class CashXTemplateListItemDto
    {
        /// <summary>模板名稱</summary>
        public string templateName { get; set; }
        /// <summary>單號（來自 cash_head.rno）</summary>
        public string rno { get; set; }
        /// <summary>報銷情景（明細 senarioname 去重，逗號分隔）</summary>
        public string senarioName { get; set; }
        /// <summary>公司別（明細 company 去重，逗號分隔）</summary>
        public string company { get; set; }
    }
}
