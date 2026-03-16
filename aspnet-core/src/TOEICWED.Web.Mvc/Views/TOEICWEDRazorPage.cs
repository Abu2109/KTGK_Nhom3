using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace TOEICWED.Web.Views;

public abstract class TOEICWEDRazorPage<TModel> : AbpRazorPage<TModel>
{
    [RazorInject]
    public IAbpSession AbpSession { get; set; }

    protected TOEICWEDRazorPage()
    {
        LocalizationSourceName = TOEICWEDConsts.LocalizationSourceName;
    }
}
