using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ProjectName.SharedKernel.WebApi.Modules.Base;

namespace EG.Shared.WebApi.Modules.Base;

public abstract class Module : IModule
{
    internal Action<IServiceCollection, WebApplicationBuilder> ConfigureBuilderServices { get; set; } = (_, _) => { };
    internal Action<IServiceProvider, WebApplication> ConfigureApplicationMiddleware { get; set; } = (_, _) => { };
    internal bool Enabled { get; private set; } = true;

    public void Override(Action<IServiceCollection, WebApplicationBuilder> configureService)
    {
        ConfigureBuilderServices = configureService;
    }

    public void Override(Action<IServiceProvider, WebApplication> configureWebApplication)
    {
        ConfigureApplicationMiddleware = configureWebApplication;
    }

    public void Override(
        Action<IServiceCollection, WebApplicationBuilder> configureService,
        Action<IServiceProvider, WebApplication> configureWebApplication)
    {
        ConfigureBuilderServices = configureService;
        ConfigureApplicationMiddleware = configureWebApplication;
    }

    public void Disable()
    {
        Enabled = false;
    }

    public void Enable()
    {
        Enabled = true;
    }

    internal void RunConfigureBuilderServices(IServiceCollection serviceCollection, WebApplicationBuilder webApplication)
    {
        ConfigureBuilderServices(serviceCollection, webApplication);
    }

    internal void RunConfigureApplicationMiddleware(IServiceProvider serviceProvider, WebApplication webApplication)
    {
        ConfigureApplicationMiddleware(serviceProvider, webApplication);
    }
}
