namespace ProjectName.SharedKernel.WebApi.Modules.Base;

public interface IModules
{
    public IModule AzureKeyVaultModule { get; }
    public IModule HealthCheckModule { get; }
    public IModule JsonModule { get; }
    public IModule OpenTelemetryModule { get; }
    public IModule AuthModule { get; }
    public IModule AzureAdModule { get; }
    public IModule Auth0Module { get; }
    public IModule KeycloakModule { get; }
    public IModule ControllersModule { get; }
    public IModule MinimalApiModule { get; }
    public IModule OpenApiModule { get; }
    public IModule FeatureToggleModule { get; }
    public IModule ServiceStatusModule { get; }
    public IModule SwaggerModule { get; }
}
