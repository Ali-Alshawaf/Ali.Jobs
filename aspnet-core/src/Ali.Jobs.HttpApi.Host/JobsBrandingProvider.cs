using Microsoft.Extensions.Localization;
using Ali.Jobs.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Ali.Jobs;

[Dependency(ReplaceServices = true)]
public class JobsBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<JobsResource> _localizer;

    public JobsBrandingProvider(IStringLocalizer<JobsResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
