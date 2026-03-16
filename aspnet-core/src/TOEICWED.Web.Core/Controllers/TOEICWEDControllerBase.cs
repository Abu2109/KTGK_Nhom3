using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace TOEICWED.Controllers
{
    public abstract class TOEICWEDControllerBase : AbpController
    {
        protected TOEICWEDControllerBase()
        {
            LocalizationSourceName = TOEICWEDConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
