using System.Threading.Tasks;

namespace Ali.Jobs.Data;

public interface IJobsDbSchemaMigrator
{
    Task MigrateAsync();
}
