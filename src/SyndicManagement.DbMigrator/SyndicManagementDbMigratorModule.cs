using SyndicManagement.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace SyndicManagement.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(SyndicManagementEntityFrameworkCoreModule),
    typeof(SyndicManagementApplicationContractsModule)
)]
public class SyndicManagementDbMigratorModule : AbpModule
{
}
