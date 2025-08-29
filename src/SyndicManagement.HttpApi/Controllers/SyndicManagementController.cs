using SyndicManagement.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace SyndicManagement.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class SyndicManagementController : AbpControllerBase
{
    protected SyndicManagementController()
    {
        LocalizationResource = typeof(SyndicManagementResource);
    }
}
