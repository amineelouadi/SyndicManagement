using Volo.Abp.Settings;

namespace SyndicManagement.Settings;

public class SyndicManagementSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(SyndicManagementSettings.MySetting1));
    }
}
