using Volo.Abp.Modularity;

namespace Ali.Jobs;

public abstract class JobsApplicationTestBase<TStartupModule> : JobsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
