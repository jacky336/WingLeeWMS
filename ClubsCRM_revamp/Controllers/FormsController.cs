using System.Web.Mvc;

namespace WebApplication.Controllers
{
    public class FormsController : Controller
    {
        [loginAuthorize(Disable = true)]
        public ActionResult General()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Advanced()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Editors()
        {
            return View();
        }
    }
}