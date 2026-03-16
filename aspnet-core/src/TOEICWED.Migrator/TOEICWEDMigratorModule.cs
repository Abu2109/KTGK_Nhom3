using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using TOEICWED.Configuration;
using TOEICWED.EntityFrameworkCore;
using TOEICWED.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace TOEICWED.Migrator;

[DependsOn(typeof(TOEICWEDEntityFrameworkModule))]
public class TOEICWEDMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public TOEICWEDMigratorModule(TOEICWEDEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(TOEICWEDMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            TOEICWEDConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TOEICWEDMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
