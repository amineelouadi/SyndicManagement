using Microsoft.Extensions.Localization;
using SyndicManagement.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace SyndicManagement;

[Dependency(ReplaceServices = true)]
public class SyndicManagementBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<SyndicManagementResource> _localizer;

    public SyndicManagementBrandingProvider(IStringLocalizer<SyndicManagementResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
