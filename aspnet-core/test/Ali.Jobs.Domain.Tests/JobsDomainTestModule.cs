using Volo.Abp.Modularity;

namespace Ali.Jobs;

[DependsOn(
    typeof(JobsDomainModule),
    typeof(JobsTestBaseModule)
)]
public class JobsDomainTestModule : AbpModule
{

}
