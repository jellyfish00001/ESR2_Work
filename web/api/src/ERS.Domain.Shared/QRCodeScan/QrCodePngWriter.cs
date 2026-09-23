using System;
using SkiaSharp;
using ZXing;
using ZXing.QrCode;

namespace ERS.QRCodeScan
{
    /// <summary>
    /// 將文字編成 QR Code PNG
    /// </summary>
    public static class QrCodePngWriter
    {
        /// <summary>
        /// 以 UTF-8 產出 PNG 位元組
        /// </summary>
        public static byte[] WritePng(string payload, int size = 300)
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                throw new ArgumentException("QR payload is empty", nameof(payload));
            }

            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            var writer = new ZXing.SkiaSharp.BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Width = size,
                    Height = size,
                    Margin = 1,
                    CharacterSet = "UTF-8"
                }
            };

            using SKBitmap bitmap = writer.Write(payload);
            using SKImage image = SKImage.FromBitmap(bitmap);
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }
    }
}
