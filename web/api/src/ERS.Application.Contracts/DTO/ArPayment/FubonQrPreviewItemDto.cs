namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 富邦 QR 預覽項目
    /// </summary>
    public class FubonQrPreviewItemDto
    {
        public string bankAccount { get; set; }

        public string twqrpPayload { get; set; }

        public string qrPngBase64 { get; set; }
    }
}
