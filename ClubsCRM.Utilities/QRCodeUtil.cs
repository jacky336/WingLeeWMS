using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;

namespace ClubsCRM.Utilities
{
    public class QRCodeUtil
    {
        public Bitmap SaveQRCodeImage(string content, int width, int height, int quietZoneSize)
        {
            try
            {
                var barcodeWriter = new BarcodeWriter<Bitmap>
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new EncodingOptions
                    {
                        Width = width,
                        Height = height,
                        Margin = quietZoneSize
                    },
                    Renderer = new BitmapRenderer()
                };

                Bitmap qrCode = barcodeWriter.Write(content);

                return qrCode;
                //qrCode.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
