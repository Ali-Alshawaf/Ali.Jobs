using Xunit;

namespace Ali.Jobs.EntityFrameworkCore;

[CollectionDefinition(JobsTestConsts.CollectionDefinitionName)]
public class JobsEntityFrameworkCoreCollection : ICollectionFixture<JobsEntityFrameworkCoreFixture>
{

}
