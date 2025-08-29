using System.Threading.Tasks;

namespace SyndicManagement.Data;

public interface ISyndicManagementDbSchemaMigrator
{
    Task MigrateAsync();
}
