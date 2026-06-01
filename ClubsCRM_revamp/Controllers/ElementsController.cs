using System.Web.Mvc;

namespace WebApplication.Controllers
{
    public class ElementsController : Controller
    {
        [loginAuthorize(Disable = true)]
        public ActionResult General()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Icons()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Buttons()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Sliders()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Timeline()
        {
            return View();
        }

        [loginAuthorize(Disable = true)]
        public ActionResult Modals()
        {
            return View();
        }
    }
}