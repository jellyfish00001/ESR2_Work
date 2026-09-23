using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ERS.Entities;

[Table("send_mobile_log")]
public class SendMobileLog : BaseEntity
{
    [Required]
    [StringLength(20)]
    [Comment("報銷單號")]
    public string rno { get; set; }
    [StringLength(10)]
    [Comment("單據類型")]
    public string formcode { get; set; }
    [StringLength(20)]
    [Comment("步驟順序")]
    public decimal seq { get; set; }
    [StringLength(50)]
    [Comment("步驟名稱")]
    public string step { get; set; }
    [StringLength(30)]
    [Comment("可簽核人工號")]
    public string emplid { get; set; }
    [StringLength(20)]
    [Comment("可簽核人部門代碼")]
    public string deptid { get; set; }
    [Comment("簽核流程對應Id")]
    public Guid flow_id { get; set; }
    [StringLength(30)]
    [Comment("簽核狀態")]
    public string signstatus { get; set; }
    [StringLength(20)]
    [Comment("MCP 回傳唯一ID")]
    public string messageid { get; set; }
    [StringLength(20)]
    [Comment("是否成功 1成功 0失敗")]
    public string sendreturncode { get; set; }
    [StringLength(200)]
    [Comment("回傳訊息")]
    public string sendreturnmessage { get; set; }
    [StringLength(30)]
    [Comment("送出狀態")]
    public string sendstatus { get; set; }
    [StringLength(20)]
    [Comment("抽單是否成功")]
    public string recallcode { get; set; }
    [StringLength(200)]
    [Comment("抽單訊息")]
    public string recallmessage { get; set; }
    [StringLength(10)]
    [Comment("是否抽單 N: 未抽單 Y: 已抽單")]
    public string recallstatus { get; set; }
    [StringLength(50)]
    [Comment("可簽核人姓名")]
    public string name { get; set; }
}
