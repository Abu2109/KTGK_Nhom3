using Abp.AspNetCore.Mvc.ViewComponents;

namespace TOEICWED.Web.Views;

public abstract class TOEICWEDViewComponent : AbpViewComponent
{
    protected TOEICWEDViewComponent()
    {
        LocalizationSourceName = TOEICWEDConsts.LocalizationSourceName;
    }
}
