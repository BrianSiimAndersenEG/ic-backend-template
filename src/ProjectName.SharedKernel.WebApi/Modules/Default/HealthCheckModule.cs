using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class HealthCheckModule : Module
{
    public const string HealthCheckEndpoint = "/healthz";
    public const string ReadyCheckEndpoint = "/readyz";

    public HealthCheckModule()
    {
        ConfigureBuilderServices += (services, _) => services
            .AddHealthChecks();

        ConfigureApplicationMiddleware += (_, app) =>
        {
            app.MapHealthChecks(HealthCheckEndpoint).AllowAnonymous();
            app.MapHealthChecks(ReadyCheckEndpoint).AllowAnonymous();
        };
    }
}
