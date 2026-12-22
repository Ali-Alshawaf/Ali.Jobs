using Ali.Jobs.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Ali.Jobs.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(JobsEntityFrameworkCoreModule),
    typeof(JobsApplicationContractsModule)
    )]
public class JobsDbMigratorModule : AbpModule
{
}
