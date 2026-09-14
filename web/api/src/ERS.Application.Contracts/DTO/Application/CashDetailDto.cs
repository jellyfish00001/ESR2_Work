using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERS.Application.Contracts.DTO.PJcode;
namespace ERS.DTO.Application
{
    public class CashDetailDto
    {
        /// <summary>
        /// id
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// 報銷類型 (CASH_1 CAHS_2 ..)
        /// </summary>
        [StringLength(20)]
        public string formcode { get; set; }

        /// <summary>
        /// 報銷單號
        /// </summary>
        [StringLength(20)]
        public string rno { get; set; }

        /// <summary>
        /// 预支单号
        /// </summary>
        public string advancerno { get; set; }

        /// <summary>
        /// 待確認 (CASH_5 預設 0)
        /// </summary>
        public int seq { get; set; }

        /// <summary>
        /// 宴客时间、需款日期（CASH_3）
        /// 稅單付訖日期/發票日期/憑證日期 (CASH_5)
        /// </summary>
        [IgnoreTimeZoneConvert]
        public DateTime? rdate { get; set; }

        /// <summary>
        /// 報銷情景id
        /// </summary>
        public Guid? senarioid { get; set; }
        /// <summary>
        /// 報銷情景名稱
        /// </summary>
        [StringLength(30)]
        public string senarioname { get; set; }

        /// <summary>
        /// 币别、币别（cash3）
        /// </summary>
        [StringLength(20)]
        public string currency { get; set; }

        /// <summary>
        /// 實際票面報銷金額
        /// </summary>
        public decimal? amount { get; set; }

        /// <summary>
        /// 依人数预算之总预算、申请金额（cash3）
        /// 稅費合計 (cash5)
        /// </summary>
        public decimal? amount1 { get; set; }

        /// <summary>
        /// 核決部门
        /// </summary>
        [StringLength(20)]
        public string deptid { get; set; }
        /// <summary>
        /// 費用歸屬部門/一般直接使用核決部门做費用歸屬部門
        /// 薪資專用
        /// </summary>
        [StringLength(20)]
        public string costdeptid { get; set; }

        /// <summary>
        /// 摘要（cash3）
        /// </summary>
        [StringLength(500)]
        public string summary { get; set; }

        /// <summary>
        /// 宴客名称
        /// </summary>
        [StringLength(100)]
        public string @object { get; set; }

        /// <summary>
        /// 公司最高主管
        /// </summary>
        [StringLength(100)]
        public string keep { get; set; }

        /// <summary>
        /// 备注（cash3）
        /// </summary>
        [StringLength(500)]
        public string remarks { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        public decimal? amount2 { get; set; }

        /// <summary>
        /// 币别
        /// </summary>
        [StringLength(10)]
        public string basecurr { get; set; }

        /// <summary>
        /// 实际支出
        /// </summary>
        public decimal? baseamt { get; set; }

        /// <summary>
        /// 客户参加人数
        /// </summary>
        public decimal? rate { get; set; }

        /// <summary>
        /// EXP02默认/预支场景code（cash3）
        /// 費用類別編號 (cash5)
        /// </summary>
        [StringLength(20)]
        public string expcode { get; set; }

        /// <summary>
        /// 交际费、预支场景（cash3）
        /// 費用類別名稱 (cash5)
        /// </summary>
        [StringLength(100)]
        public string expname { get; set; }

        /// <summary>
        /// 會計科目 71412000
        /// </summary>
        [StringLength(20)]
        public string acctcode { get; set; }

        /// <summary>
        /// 交際費-其他
        /// </summary>
        [StringLength(50)]
        public string acctname { get; set; }

        /// <summary>
        /// 预定冲账日期（cash3）
        /// </summary>
        public DateTime? revsdate { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        [StringLength(20)]
        public string paytyp { get; set; }

        /// <summary>
        /// 请款方式（cash3）
        /// </summary>
        [StringLength(50)]
        public string payname { get; set; }

        /// <summary>
        /// 收款人工號
        /// </summary>
        [StringLength(20)]
        public string payeeid { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        [StringLength(200)]
        public string payeename { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        [StringLength(200)]
        public string payeeaccount { get; set; }

        /// <summary>
        /// 银行信息
        /// </summary>
        [StringLength(100)]
        public string bank { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        [StringLength(1)]
        public string stat { get; set; }

        /// <summary>
        /// 收款人部門
        /// </summary>
        [StringLength(20)]
        public string payeedeptid { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        public decimal? advanceamount { get; set; }

        /// <summary>
        /// 待確認 NULL
        /// </summary>
        [StringLength(20)]
        public string advancecurrency { get; set; }

        /// <summary>
        /// 稅費合計
        /// </summary>
        public decimal? advancebaseamount { get; set; }

        /// <summary>
        /// 稅單號碼/發票號碼/憑證號碼 (CASH_5)
        /// </summary>
        [StringLength(50)]
        public string invoice { get; set; }

        /// <summary>
        /// 發票稅前金額
        /// </summary>
        public decimal? pretaxamount { get; set; }

        /// <summary>
        /// 進口稅/其它費用
        /// </summary>
        public decimal? importtax { get; set; }

        /// <summary>
        /// 營業稅
        /// </summary>
        public decimal? taxexpense { get; set; }

        /// <summary>
        /// 不含稅金額
        /// </summary>
        public decimal? exclusiveTaxAmt { get; set; }

        /// <summary>
        /// 宴客地點
        /// </summary>
        [StringLength(200)]
        public string treataddress { get; set; }

        /// <summary>
        /// 客户参加其他成员
        /// </summary>
        [StringLength(200)]
        public string otherobject { get; set; }

        /// <summary>
        /// 客户参与人数
        /// </summary>
        public decimal? objectsum { get; set; }

        /// <summary>
        /// 公司最高主管所屬类别
        /// </summary>
        [StringLength(50)]
        public string keepcategory { get; set; }

        /// <summary>
        /// 公司其他成员
        /// </summary>
        [StringLength(200)]
        public string otherkeep { get; set; }

        /// <summary>
        /// 公司参与人数
        /// </summary>
        public decimal? keepsum { get; set; }

        /// <summary>
        /// 是否符合我方人數規範 Y/N
        /// </summary>
        public string isaccordnumber { get; set; }

        /// <summary>
        /// 是否符合我方人數規範 若否请说明原因
        /// </summary>
        [StringLength(200)]
        public string notaccordreason { get; set; }

        /// <summary>
        /// 实际支出
        /// </summary>
        public decimal? actualexpense { get; set; }

        /// <summary>
        /// 待確認
        /// </summary>
        public decimal? lastexpense { get; set; }

        /// <summary>
        /// 是否符合費用規範 Y/N
        /// </summary>
        public string isaccordcost { get; set; }

        /// <summary>
        /// 超出預算金額
        /// </summary>
        public decimal? overbudget { get; set; }

        /// <summary>
        /// 不符合費用規範的选项 （0/1）
        /// </summary>
        [StringLength(100)]
        public string processmethod { get; set; }

        /// <summary>
        /// 客戶/賓客最高主管姓名/職稱
        /// </summary>
        [StringLength(200)]
        public string custsuperme { get; set; }

        /// <summary>
        /// 餐飲宴客時間段(0/1/2)
        /// </summary>
        public int flag { get; set; }

        /// <summary>
        /// 廠商統一編號
        /// </summary>
        [StringLength(50)]
        public string unifycode { get; set; }

        /// <summary>
        /// 餐飲宴客時間段内容
        /// </summary>
        [StringLength(200)]
        public string treattime { get; set; }

        /// <summary>
        /// 推貿費
        /// </summary>
        public decimal? tradePromotionFee { get; set; }

        /// <summary>
        /// 稅基
        /// </summary>
        public decimal? taxbaseamount { get; set; }

        /// <summary>
        /// Retention IVA
        /// </summary>
        public decimal? retentionIVA { get; set; }

        /// <summary>
        /// Retention ISR
        /// </summary>
        public decimal? retentionISR { get; set; }

        /// <summary>
        /// 報單號碼
        /// </summary>
        [StringLength(50)]
        public string requestrno { get; set; }

        /// <summary>
        /// 时间差异原因(201a)
        /// </summary>
        [StringLength(300)]
        public string datediffreason { get; set; }

        /// <summary>
        /// 实际报销(201a) 實際支出
        /// </summary>
        public decimal? paymentexpense { get; set; }

        /// <summary>
        /// 待確認
        /// </summary>
        [StringLength(100)]
        public string assignment { get; set; }

        /// <summary>
        /// 招待日期
        /// </summary>
        public DateTime? hospdate { get; set; }

        /// <summary>
        /// 紀錄是否為佔存 (Y/N)
        /// </summary>
        [StringLength(1)]
        public string istemp { get; set; }

        /// <summary>
        /// 資料新增時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 延期天數
        /// </summary>
        public int delaydays { get; set; }

        /// <summary>
        /// 延期原因
        /// </summary>
        public string delayreason { get; set; }

        /// <summary>
        /// [Comment("城市(公出誤餐費)")]
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// [Comment("出发时间(公出誤餐費)")]
        /// </summary>
        public DateTime? gotime { get; set; }

        /// <summary>
        /// [Comment("回到时间(公出誤餐費)")]
        /// </summary>
        public DateTime? backtime { get; set; }

        /// <summary>
        /// [Comment("起始地 (自駕油費）")]
        /// </summary>
        public string location { get; set; }
        /// <summary>
        /// [Comment("車型 (自駕油費）")]
        /// </summary>
        public int cartype { get; set; }
        /// <summary>
        /// [Comment("公里數 (自駕油費）")]
        /// </summary>
        public decimal? journey { get; set; }
        /// <summary>
        /// 待確認
        /// </summary>
        [StringLength(20)]
        public string companycode { get; set; }
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }
        /// <summary>
        /// 銷售方稅號(原在invoice)
        /// </summary>
        public string paymentNo { get; set; }
        /// <summary>
        /// 税金损失/個人承擔稅金(原在invoice)
        /// </summary>
        public decimal taxloss { get; set; }
        /// <summary>
        /// Project code
        /// </summary>
        public PjcodeDto pjcodeDto { get; set; }
        /// <summary>
        /// Project code
        /// </summary>
        public string vendorCode { get; set; }
        /// <summary>
        /// Project code
        /// </summary>
        public string vendorCodeName { get; set; }

        /// <summary>
        /// UBER 終點
        /// </summary>
        public string destination { get; set; }

        /// <summary>
        /// UBER 起點
        /// </summary>
        public string origin { get; set; }

        /// <summary>
        /// 成本部門
        /// </summary>
        public List<departCost> deptList { get; set; }
        /// <summary>
        /// 發票清單
        /// </summary>
        public List<InvoiceDto> invList { get; set; }
        /// <summary>
        /// 檔案清單
        /// </summary>
        public List<CashFileDto> fileList { get; set; }
        public string? cuser { get; set; }
        public string? expDigest { get; set; }

        public string? Passenger { get; set; }
        public string? collectionNo { get; set; }
        public string? projectcode { get; set; }

        /// <summary>
        /// 提單號碼/費用摘要
        /// </summary>
        public string billNoAndSummary { get; set; }

    }
    public class departCost
    {
        public Guid? id { get; set; }

        /// <summary>
        /// 部門Id
        /// </summary>
        public string deptId { get; set; }
        /// <summary>
        /// 部門分擔比率
        /// </summary>
        public int percent { get; set; }
        /// <summary>
        /// 票面金額
        /// </summary>
        public decimal amount { get; set; }
        /// <summary>
        /// 本位金額
        /// </summary>
        public decimal? baseamount { get; set; }
        /// <summary>
        /// 可扣抵稅金票面金額
        /// </summary>
        public decimal DeductableTaxAmount { get; set; }
        /// <summary>
        /// 可扣抵稅金票面金額
        /// </summary>
        public decimal BasedeductableTaxAmount { get; set; }
        /// <summary>
        /// 個人承擔稅損
        /// </summary>
        public decimal TaxLoss { get; set; }
        /// <summary>
        /// 個人承擔稅損
        /// </summary>
        public decimal BaseTaxLoss { get; set; }
    }
    public class signCost
    {
        public string deptid { get; set; }
        public decimal? cost { get; set; }
    }
}

