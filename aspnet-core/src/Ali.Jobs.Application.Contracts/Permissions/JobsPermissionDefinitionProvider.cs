using Ali.Jobs.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Ali.Jobs.Permissions;

public class JobsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(JobsPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(JobsPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<JobsResource>(name);
    }
}
