using System.Web.Mvc;
using Chapchap.Presenters;

namespace Chapchap.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";
            // SocketManager.GetInstance.SendQuery("lilou","ode");
            
            return View();
        }
    }
}
