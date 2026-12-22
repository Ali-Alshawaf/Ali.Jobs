using Ali.Jobs.Samples;
using Xunit;

namespace Ali.Jobs.EntityFrameworkCore.Applications;

[Collection(JobsTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<JobsEntityFrameworkCoreTestModule>
{

}
