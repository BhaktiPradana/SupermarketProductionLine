using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing;
using System.IO;

namespace InventoryProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QRController : ControllerBase
    {

        [HttpGet("GenerateImage")]
        public IActionResult GenerateQRCodeImage([FromQuery] string content, int size = 10)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("QR Code content cannot be empty.");
            }

            try
            {

                using (var qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                    using (var qrCode = new QRCoder.QRCode(qrCodeData))
                    {

                        using (Bitmap qrCodeImage = qrCode.GetGraphic(size))
                        {
                            using (var stream = new MemoryStream())
                            {

                                qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                                stream.Seek(0, SeekOrigin.Begin);
                                return File(stream.ToArray(), "image/png");
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

                return StatusCode(500, $"Failed to generate QR Code: {ex.Message}");
            }
        }
    }
}
