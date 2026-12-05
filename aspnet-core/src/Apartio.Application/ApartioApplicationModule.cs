using Apartio.DependencyResolver;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;
using Volo.Abp.TenantManagement;

namespace Apartio;

[DependsOn(
    typeof(ApartioDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(ApartioApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(AbpSettingsModule),
    typeof(AbpBackgroundWorkersModule),
    typeof(AbpMapperlyModule)
    )]

public class ApartioApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context) => context.Services.ResolveApp();
    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
    }
}
