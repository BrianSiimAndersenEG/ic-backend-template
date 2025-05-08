using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class OpenApiModule : Module
{
    public OpenApiModule()
    {
        ConfigureBuilderServices += (services, _) =>
        {
            services.AddOpenApi();
        };

        ConfigureApplicationMiddleware += (provider, application) =>
        {
            application.MapOpenApi();
        };
    }
}
