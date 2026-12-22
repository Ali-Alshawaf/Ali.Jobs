using Ali.Jobs.Samples;
using Xunit;

namespace Ali.Jobs.EntityFrameworkCore.Domains;

[Collection(JobsTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<JobsEntityFrameworkCoreTestModule>
{

}
