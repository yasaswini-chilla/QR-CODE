
using qrcode1.Models;
using QRCoder;
using System;
using System.Web.Mvc;

namespace qrcode1.Controllers
{
    public class HomeController : Controller
    {
        // GET Method
        public ActionResult CreateQRCode()
        {
            return View(new QRCodeModel());
        }

        // POST Method
        [HttpPost]
        public ActionResult CreateQRCode(QRCodeModel qrCodeModel)
        {
            // Check empty input
            if (string.IsNullOrWhiteSpace(qrCodeModel.QRCodeText))
            {
                ModelState.AddModelError(
                    "QRCodeText",
                    "Please enter some text."
                );

                return View("CreateQRCode", qrCodeModel);
            }

            // Prepare QR Code content
            string qrText = qrCodeModel.QRCodeText;

            if (qrCodeModel.QRCodeType == "Phone")
            {
                qrText = "tel:" + qrText;
            }
            else if (qrCodeModel.QRCodeType == "URL")
            {
                qrText = qrCodeModel.QRCodeText;
            }
            else if (qrCodeModel.QRCodeType == "Text")
            {
                qrText = qrCodeModel.QRCodeText;
            }
            else
            {
                ModelState.AddModelError(
                    "QRCodeType",
                    "Please select a QR Code type."
                );

                return View("CreateQRCode", qrCodeModel);
            }

            // Generate QR Code
            QRCodeGenerator codeGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData = codeGenerator.CreateQrCode(
                qrText,
                QRCodeGenerator.ECCLevel.Q
            );

            // Convert QR Code into PNG
            PngByteQRCode pngByte = new PngByteQRCode(qrCodeData);

            byte[] qrByte = pngByte.GetGraphic(20);

            //  Convert into Base64
            string base64Url = Convert.ToBase64String(qrByte);

            qrCodeModel.QRImageUrl =
                "data:image/png;base64," + base64Url;

            // Return View
            return View("CreateQRCode", qrCodeModel);
        }
    }
}
