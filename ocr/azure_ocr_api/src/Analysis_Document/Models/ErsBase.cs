namespace Analysis_Document.Models
{
    public class ErsBase
    {
    public string? rno { get; set; }
    public int item { get; set; }=0;
    public string? fileType { get; set; }
    public string? fileName { get; set; }
    public string? formCode { get; set; }
    public string? tofn { get; set; }
    public int itemb { get; set; }=0;
    public DateOnly rdate { get; set; }
    public string? currency { get; set; }
    public int amount1 { get; set; }=0;
    public string? deptid { get; set; }
    public string? summary { get; set; }
    public string? keep { get; set; }
    public string? remarks { get; set; }
    public int amount2 { get; set; }=0;
    public string? baseCurr { get; set; }
    public int baseAmt  { get; set; }=0;
    public int rate { get; set; }=0;
    public string? expcode { get; set; }
    public string? expname { get; set; }
    public string? acctcode { get; set; }
    public string? acctname { get; set; }
    public DateOnly revsdate { get; set; }
    public string? invoice { get; set; }
    public int pretaxamoun { get; set; }=0;
    public int taxexpense { get; set; }=0;
    public string? treataddress { get; set; }
    public int keepsum { get; set; }=0;
    public int actualexpense { get; set; }=0;
    public int overbudget { get; set; }=0;
    public string? unifycode { get; set; }
    public string? treattime { get; set; }
    public string? requestrno { get; set; }
    public DateOnly hospdate { get; set; }
    public int flag { get; set; }=0;
    }
}