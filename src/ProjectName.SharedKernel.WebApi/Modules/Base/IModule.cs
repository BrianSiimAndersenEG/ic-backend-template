using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Base;

public interface IModule
{
    public void Override(Action<IServiceCollection, WebApplicationBuilder> configureService);
    public void Override(Action<IServiceProvider, WebApplication> configureWebApplication);
    public void Override(Action<IServiceCollection, WebApplicationBuilder> configureService, Action<IServiceProvider, WebApplication> configureWebApplication);
    public void Disable();
    public void Enable();
}
