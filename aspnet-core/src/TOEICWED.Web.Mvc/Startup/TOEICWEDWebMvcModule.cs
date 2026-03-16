using Abp.Modules;
using Abp.Reflection.Extensions;
using TOEICWED.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace TOEICWED.Web.Startup;

[DependsOn(typeof(TOEICWEDWebCoreModule))]
public class TOEICWEDWebMvcModule : AbpModule
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfigurationRoot _appConfiguration;

    public TOEICWEDWebMvcModule(IWebHostEnvironment env)
    {
        _env = env;
        _appConfiguration = env.GetAppConfiguration();
    }

    public override void PreInitialize()
    {
        Configuration.Navigation.Providers.Add<TOEICWEDNavigationProvider>();
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TOEICWEDWebMvcModule).GetAssembly());
    }
}
