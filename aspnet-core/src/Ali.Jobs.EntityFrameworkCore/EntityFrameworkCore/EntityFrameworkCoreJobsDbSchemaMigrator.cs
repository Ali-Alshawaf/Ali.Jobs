using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ali.Jobs.Data;
using Volo.Abp.DependencyInjection;

namespace Ali.Jobs.EntityFrameworkCore;

public class EntityFrameworkCoreJobsDbSchemaMigrator
    : IJobsDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreJobsDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the JobsDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<JobsDbContext>()
            .Database
            .MigrateAsync();
    }
}
