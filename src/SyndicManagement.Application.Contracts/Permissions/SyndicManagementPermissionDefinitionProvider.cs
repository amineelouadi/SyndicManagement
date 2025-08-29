using SyndicManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace SyndicManagement.Permissions;

public class SyndicManagementPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(SyndicManagementPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(SyndicManagementPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(SyndicManagementPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(SyndicManagementPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(SyndicManagementPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(SyndicManagementPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SyndicManagementResource>(name);
    }
}
