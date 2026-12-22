using Volo.Abp.Modularity;

namespace Ali.Jobs;

/* Inherit from this class for your domain layer tests. */
public abstract class JobsDomainTestBase<TStartupModule> : JobsTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
