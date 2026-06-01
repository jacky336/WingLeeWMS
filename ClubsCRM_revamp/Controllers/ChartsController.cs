using System.Web.Mvc;

namespace WebApplication.Controllers
{
    public class ChartsController : Controller
    {
        [loginAuthorize(Disable = true)]
        public ActionResult ChartJs()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Morris()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Flot()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Inline()
        {
            return View();
        }
    }
}