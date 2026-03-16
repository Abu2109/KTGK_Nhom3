using Abp.AspNetCore.Mvc.Authorization;
using TOEICWED.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace TOEICWED.Web.Controllers;

[AbpMvcAuthorize]
public class AboutController : TOEICWEDControllerBase
{
    public ActionResult Index()
    {
        return View();
    }
}
