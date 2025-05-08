using ProjectName.SharedKernel.WebApi.Modules.Default;
using ProjectName.SharedKernel.WebApi.Modules.Optional;

namespace ProjectName.SharedKernel.WebApi.Modules.Base;

public record Modules(
    AzureKeyVaultModule AzureKeyVaultModule,
    HealthCheckModule HealthCheckModule,
    JsonModule JsonModule,
    OpenTelemetryModule OpenTelemetryModule,
    AuthModule AuthModule,
    AzureAdModule AzureAdModule,
    Auth0Module Auth0Module,
    KeycloakModule KeycloakModule,
    ControllersModule ControllersModule,
    MinimalApiModule MinimalApiModule,
    OpenApiModule OpenApiModule,
    FeatureToggleModule FeatureToggleModule,
    ServiceStatusModule ServiceStatusModule,
    SwaggerModule SwaggerModule)
{
    public void ApplyOptions(Action<IModules> modules)
    {
        modules(new ModulesIModules(this));
    }
}

internal class ModulesIModules(Modules modules) : IModules
{
    public IModule AzureKeyVaultModule => modules.AzureKeyVaultModule;
    public IModule HealthCheckModule => modules.HealthCheckModule;
    public IModule JsonModule => modules.JsonModule;
    public IModule OpenTelemetryModule => modules.OpenTelemetryModule;
    public IModule AuthModule => modules.AuthModule;
    public IModule AzureAdModule => modules.AzureAdModule;
    public IModule Auth0Module => modules.Auth0Module;
    public IModule KeycloakModule => modules.KeycloakModule;
    public IModule ControllersModule => modules.ControllersModule;
    public IModule MinimalApiModule => modules.MinimalApiModule;
    public IModule OpenApiModule => modules.OpenApiModule;
    public IModule FeatureToggleModule => modules.FeatureToggleModule;
    public IModule ServiceStatusModule => modules.ServiceStatusModule;
    public IModule SwaggerModule => modules.SwaggerModule;
}
