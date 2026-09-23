namespace ERS.DTO.Account
{
  /// <summary>
  /// 銀行 code 與 name，供 MY 地區依 VCF account_number 對應銀行顯示名稱
  /// </summary>
  public class BankCodeNameDto
  {
    public string code { get; set; }
    public string name { get; set; }
  }
}
