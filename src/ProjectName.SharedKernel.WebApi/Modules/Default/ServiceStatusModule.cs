using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class ServiceStatusModule : Module
{
    public ServiceStatusModule(IConfiguration configuration)
    {
        ConfigureApplicationMiddleware += (_, app) =>
        {
            var version = configuration.GetSection("AppSettings:Ops:Version").Get<string>() ?? "local";
            app.MapGet("/version", () => version).AllowAnonymous();
        };
    }
}
