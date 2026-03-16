using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using TOEICWED.EntityFrameworkCore;
using TOEICWED.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace TOEICWED.Web.Tests;

[DependsOn(
    typeof(TOEICWEDWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class TOEICWEDWebTestModule : AbpModule
{
    public TOEICWEDWebTestModule(TOEICWEDEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TOEICWEDWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(TOEICWEDWebMvcModule).Assembly);
    }
}