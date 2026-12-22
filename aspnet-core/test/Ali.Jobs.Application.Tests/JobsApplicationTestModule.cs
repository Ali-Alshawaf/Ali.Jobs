using Volo.Abp.Modularity;

namespace Ali.Jobs;

[DependsOn(
    typeof(JobsApplicationModule),
    typeof(JobsDomainTestModule)
)]
public class JobsApplicationTestModule : AbpModule
{

}
