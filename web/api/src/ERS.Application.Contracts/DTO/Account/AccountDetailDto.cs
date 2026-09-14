using System;

namespace ERS.DTO.Account
{
    public class AccountDetailDto
    {
        public string rNo { get; set; } // 申請單號
        public string docNo { get; set; } // 傳票號
        public DateTime? documentDate { get; set; } // 单据日期
        public DateTime? postingDate { get; set; } // 过账日期
        public string companyCode { get; set; } // 公司代码
        public string currencyKey { get; set; } // 货币键
        public decimal? exchangeRate { get; set; } // 汇率
        public string reference { get; set; } // 参考
        public string documentHeaderText { get; set; } // 单据抬头文本
        public string documentType { get; set; } // 单据类型
        public string postingKey { get; set; } // 过账码
        public string accountNumber { get; set; } // 科目编号（总账/客户/供应商）
        public string specialGLIndicator { get; set; } // 特别总账标识
        public decimal? amountInDocCurrency { get; set; } // 单据货币金额（含税金额）
        public decimal? amountInLocalCurrency { get; set; } // 本位货币金额（含税金额）
        public string paymentTerm { get; set; } // 付款条件
        public string paymentMethod { get; set; } // 付款方式
        public DateTime? baselineDate { get; set; } // 基准日期
        public string taxCode { get; set; } // 税码
        public decimal? taxBaseAmount { get; set; } // 税基金额
        public decimal? lcTaxBaseAmount { get; set; } // 本位货币税基金额
        public string withholdingTaxType { get; set; } // 扣缴税类型
        public string withholdingTaxCode { get; set; } // 扣缴税代码
        public decimal? withholdingTaxBaseAmount { get; set; } // 扣缴税基金额
        public decimal? withholdingTaxAmount { get; set; } // 扣缴税金额
        public string costCenter { get; set; } // 成本中心
        public string order { get; set; } // 订单
        public string lineText { get; set; } // 行项目文本
        public string assignmentNumber { get; set; } // 分配编号
        public string profitCenter { get; set; } // 利润中心
        public string partnerProfitCenter { get; set; } // 合作方利润中心
        public string customerCode { get; set; } // 客户代码（如：账单方）
        public string plant { get; set; } // 工厂
        public string businessType { get; set; } // 业务类型
        public string endCustomer { get; set; } // 最终客户
        public string materialDivision { get; set; } // 物料领域
        public string salesDivision { get; set; } // 销售部门
        public string reference1 { get; set; } // 参考1
        public string reference2 { get; set; } // 参考2
        public string reference3 { get; set; } // 参考3
        public string unifyCode { get; set; } // 统一代码
        public string certificate { get; set; } // 证书
        public int carryItem { get; set; }
        public int seq { get; set; }

    }
}