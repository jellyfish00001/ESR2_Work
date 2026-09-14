using System.Text;

namespace ERS.Model.Print
{
    /// <summary>
    /// 列印模板上下文：封裝模板原文、body 區塊與輸出緩衝區。
    /// </summary>
    public class PrintTemplateContext
    {
        /// <summary>模板完整 HTML。</summary>
        public string ReadHtml { get; set; }

        /// <summary>模板 body 區塊。</summary>
        public string BodyHtml { get; set; }

        /// <summary>最終輸出 HTML 組裝緩衝區。</summary>
        public StringBuilder Html { get; } = new();

        /// <summary>模板內容替換緩衝區。</summary>
        public StringBuilder HtmlContent { get; } = new();
    }
}
