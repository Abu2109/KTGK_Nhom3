using Microsoft.AspNetCore.Mvc;
using TOEICWED.Controllers;

namespace TOEICWED.Web.Controllers
{
    public class HomeController : TOEICWEDControllerBase
    {
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Exam");
        }
    }
}