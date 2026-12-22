using System;
using System.Collections.Generic;
using System.Text;
using Ali.Jobs.Localization;
using Volo.Abp.Application.Services;

namespace Ali.Jobs;

/* Inherit your application services from this class.
 */
public abstract class JobsAppService : ApplicationService
{
    protected JobsAppService()
    {
        LocalizationResource = typeof(JobsResource);
    }
}
