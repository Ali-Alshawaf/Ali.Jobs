using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Ali.Jobs.Data;

/* This is used if database provider does't define
 * IJobsDbSchemaMigrator implementation.
 */
public class NullJobsDbSchemaMigrator : IJobsDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
