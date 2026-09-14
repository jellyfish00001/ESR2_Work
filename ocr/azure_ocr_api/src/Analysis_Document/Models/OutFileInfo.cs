namespace Analysis_Document.Models
{
    public class OutFileInfo
    {
    public string? fileType { get; set; }
    public string? fileName { get; set; }
    public string? customerTaxId { get; set; }
    public string? invoiceDate { get; set; }
    public string? invoiceId { get; set; }
    public double invoiceTotal{ get; set; }
    public string? items { get; set; }
    public double subTotal{ get; set; }
    public double totalTax{ get; set; }
    public string? vendorName { get; set; }
    public string? vendorTaxId { get; set; }
    }
}