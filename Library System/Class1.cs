using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using QRCoder;

namespace Library_System
{
    public static class QrHandler
    {
        /// <summary>
        /// Generates a QR Code bitmap and returns its raw byte array representation.
        /// </summary>
        public static byte[] GenerateQrCodeBytes(string textPayload)
        {
            if (string.IsNullOrWhiteSpace(textPayload)) return null;

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(textPayload, QRCodeGenerator.ECCLevel.Q))
                {
                    using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                    {
                        // Directly retrieves ultra-fast raw PNG bytes without memory stream overhead
                        return qrCode.GetGraphic(20);
                    }
                }
            }
        }
    }
}