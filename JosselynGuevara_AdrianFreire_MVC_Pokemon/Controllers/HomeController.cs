using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Pokemon World";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Josselyn Guevara";

            return View();
        }
    }
}