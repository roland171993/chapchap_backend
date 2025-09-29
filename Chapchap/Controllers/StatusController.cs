using System;
using System.Drawing;
using System.IO;
using System.Web.Mvc;
using Chapchap.Presenters;
using Chapchap.Utils;
using QRCoder;

namespace Chapchap.Controllers
{
    public class StatusController : Controller
    {

        string serverUrl = "";
        string serverPort = "";
        public ActionResult Index()
        {
            serverUrl = SocketManager.GetInstance.GetUrl();
            serverPort = SocketManager.GetInstance.GetPort();
            if (Uti.IsNullOrEmpty(serverUrl) || Uti.IsNullOrEmpty(serverPort))
            {
                return View();
            }
            else
            {
                var obj = new
                {
                    serverUrl = serverUrl,
                    serverPort = serverPort
                };
                string qrText = Uti.ToStringSerialized(obj);
                ViewBag.serverUrl = serverUrl;
                ViewBag.serverPort = serverPort;
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(10);

                return View(BitmapToBytes(qrCodeImage)); 
            }
            
        }
        
        private static Byte[] BitmapToBytes(Bitmap img)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }
        
        // GET: Status
//        public async Task<ActionResult> Index()
//        {
//            var log_table = db.log_table.Include(l => l.type_log);
//            return View(await log_table.ToListAsync());
//        }
    }
}