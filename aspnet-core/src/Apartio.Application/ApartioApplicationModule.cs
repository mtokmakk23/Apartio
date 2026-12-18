using Apartio.DependencyResolver;
using Apartio.Permissions;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Authorization.Permissions;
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
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.ResolveApp();

        // System admins (UserAdmin) are granted every permission. Put this provider first so it
        // is evaluated before the stored grants.
        Configure<AbpPermissionOptions>(options =>
        {
            options.ValueProviders.Insert(0, typeof(SystemAdminPermissionValueProvider));
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
    }
}
