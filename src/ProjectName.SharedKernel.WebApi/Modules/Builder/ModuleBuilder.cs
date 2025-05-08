using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectName.SharedKernel.WebApi.Modules.Base;
using ProjectName.SharedKernel.WebApi.Modules.Default;
using ProjectName.SharedKernel.WebApi.Modules.Optional;

namespace ProjectName.SharedKernel.WebApi.Modules.Builder;

internal class ModuleBuilder(IConfiguration configuration)
{
    private readonly List<Module> _modules = [];

    internal void CreateModules(Action<IModules> options)
    {
        var modules = new ProjectName.SharedKernel.WebApi.Modules.Base.Modules(
            AzureKeyVaultModule: new AzureKeyVaultModule(configuration),
            HealthCheckModule: new HealthCheckModule(),
            JsonModule: new JsonModule(),
            OpenTelemetryModule: new OpenTelemetryModule(configuration),
            AuthModule: new AuthModule(),
            AzureAdModule: new AzureAdModule(configuration),
            Auth0Module: new Auth0Module(configuration),
            KeycloakModule: new KeycloakModule(configuration),
            ControllersModule: new ControllersModule(),
            MinimalApiModule: new MinimalApiModule(),
            OpenApiModule: new OpenApiModule(),
            FeatureToggleModule: new FeatureToggleModule(configuration),
            ServiceStatusModule: new ServiceStatusModule(configuration),
            SwaggerModule: new SwaggerModule());

        modules.ApplyOptions(options);

        foreach (var property in modules.GetType().GetProperties())
        {
            if (property.GetValue(modules) is Module { Enabled: true } module)
            {
                _modules.Add(module);
            }
        }
    }

    internal void AddBuilderServices(IServiceCollection serviceCollection, WebApplicationBuilder webApplication)
    {
        foreach (var module in _modules)
        {
            module.RunConfigureBuilderServices(serviceCollection, webApplication);
        }
    }

    internal void AddApplicationMiddleware(IServiceProvider serviceProvider, WebApplication webApplication)
    {
        foreach (var module in _modules)
        {
            module.RunConfigureApplicationMiddleware(serviceProvider, webApplication);
        }
    }
}
