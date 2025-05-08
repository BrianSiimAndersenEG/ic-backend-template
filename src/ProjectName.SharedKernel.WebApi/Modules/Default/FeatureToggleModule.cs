using EG.Shared.WebApi.Modules.Base;
using Microsoft.Extensions.Configuration;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class FeatureToggleModule : Module
{
    public FeatureToggleModule(IConfiguration configuration)
    {
        ConfigureBuilderServices += (services, _) =>
        {
            services.AddFeatureManagement(configuration.GetSection("AppSettings:FeatureFlags"))
                .AddFeatureFilter<PercentageFilter>()
                .AddFeatureFilter<TimeWindowFilter>();
        };
    }
}
