using Volo.Abp.Settings;

namespace Ali.Jobs.Settings;

public class JobsSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(JobsSettings.MySetting1));
    }
}
