using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace SyndicManagement.Data;

/* This is used if database provider does't define
 * ISyndicManagementDbSchemaMigrator implementation.
 */
public class NullSyndicManagementDbSchemaMigrator : ISyndicManagementDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
