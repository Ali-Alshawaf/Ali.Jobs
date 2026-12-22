using Ali.Jobs.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Ali.Jobs.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class JobsController : AbpControllerBase
{
    protected JobsController()
    {
        LocalizationResource = typeof(JobsResource);
    }
}
