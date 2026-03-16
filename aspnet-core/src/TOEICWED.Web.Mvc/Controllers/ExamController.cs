using Microsoft.AspNetCore.Mvc;
using TOEICWED.Controllers;

namespace TOEICWED.Web.Controllers
{
    public class ExamController : TOEICWEDControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Result()
        {
            return View();
        }
    }
}