using Abp.Modules;
using Abp.Reflection.Extensions;
using TOEICWED.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace TOEICWED.Web.Host.Startup
{
    [DependsOn(
       typeof(TOEICWEDWebCoreModule))]
    public class TOEICWEDWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public TOEICWEDWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TOEICWEDWebHostModule).GetAssembly());
        }
    }
}
