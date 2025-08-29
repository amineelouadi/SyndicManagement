using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SyndicManagement.Data;
using Volo.Abp.DependencyInjection;

namespace SyndicManagement.EntityFrameworkCore;

public class EntityFrameworkCoreSyndicManagementDbSchemaMigrator
    : ISyndicManagementDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreSyndicManagementDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the SyndicManagementDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<SyndicManagementDbContext>()
            .Database
            .MigrateAsync();
    }
}
