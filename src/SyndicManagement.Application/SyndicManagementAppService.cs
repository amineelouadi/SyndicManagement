using SyndicManagement.Localization;
using Volo.Abp.Application.Services;

namespace SyndicManagement;

/* Inherit your application services from this class.
 */
public abstract class SyndicManagementAppService : ApplicationService
{
    protected SyndicManagementAppService()
    {
        LocalizationResource = typeof(SyndicManagementResource);
    }
}
