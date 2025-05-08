using System.Reflection;
using Figgle;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectName.SharedKernel.WebApi.Modules.Base;
using ProjectName.SharedKernel.WebApi.Modules.Builder;

namespace ProjectName.SharedKernel.WebApi;

public class Builder(Assembly assembly, string serviceName)
{
    private Action<IModules> _options = _ => { };
    private Action<IServiceCollection, WebApplicationBuilder> _configureBuilderServices = (_, _) => { };
    private Action<IServiceProvider, WebApplication> _configureApplicationMiddleware = (_, _) => { };

    public Builder WithOptions(Action<IModules> options)
    {
        _options = options;
        return this;
    }

    public Builder ConfigureApplicationMiddleware(Action<IServiceProvider, WebApplication> action)
    {
        _configureApplicationMiddleware = action;
        return this;
    }

    public Builder ConfigureBuilderServices(Action<IServiceCollection, WebApplicationBuilder> action)
    {
        _configureBuilderServices = action;
        return this;
    }

    public WebApp Build(string[] args)
    {
        return Setup(args);
    }

    private WebApp Setup(string[] args)
    {
        var webApplicationBuilder = WebApplication.CreateBuilder(args);

        // We clear providers to avoid an access error trying to write to the eventlog. This happens when the framework handles an exception.
        // Unexpected exception in HttpConnection.ProcessRequestsAsync. System.AggregateException: An error occurred while writing to logger(s). (Cannot open log for source '.NET Runtime'. You may not have write access.)
        webApplicationBuilder.Logging.ClearProviders().AddConsole();

        // Store serviceName in Properties
        webApplicationBuilder.Configuration["ServiceName"] = serviceName;

        // Default modules and apply options hook
        var moduleBuilder = new ModuleBuilder(webApplicationBuilder.Configuration);
        moduleBuilder.CreateModules(_options);

        // Service registration
        moduleBuilder.AddBuilderServices(webApplicationBuilder.Services, webApplicationBuilder);
        _configureBuilderServices(webApplicationBuilder.Services, webApplicationBuilder);

        // Build
        var webApplication = webApplicationBuilder.Build();

        // Middleware registration
        moduleBuilder.AddApplicationMiddleware(webApplication.Services, webApplication);
        _configureApplicationMiddleware(webApplication.Services, webApplication);

        // Lifetime hooks
        webApplication.Lifetime.ApplicationStarted.Register(() =>
        {
            webApplication.Logger.LogInformation("WebApi {ServiceName} has done startup. Calling ApplicationStarted", serviceName);
            Console.WriteLine(FiggleFonts.Standard.Render("ProjectName ModuleName"));
            Console.WriteLine(@$"{serviceName} has started >\");
        });
        webApplication.Lifetime.ApplicationStopping.Register(() =>
        {
            webApplication.Logger.LogInformation("WebApi {ServiceName} has started shutdown. Calling ApplicationStopping", serviceName);
        });
        webApplication.Lifetime.ApplicationStopped.Register(() =>
        {
            webApplication.Logger.LogInformation("WebApi {ServiceName} has stopped.", serviceName);
        });

        return new WebApp(webApplication);
    }
}
