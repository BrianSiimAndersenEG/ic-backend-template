using Asp.Versioning;
using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ProjectName.SharedKernel.WebApi.Conventions;

namespace ProjectName.SharedKernel.WebApi.Modules.Optional;

public class ControllersModule : Module
{
    public ControllersModule()
    {
        Disable();

        ConfigureBuilderServices += (services, _) =>
        {
            services.AddControllers(options =>
                options.Conventions.Add(new RoutePrefixConvention("api/v{version:apiVersion}")));

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            });
        };

        ConfigureApplicationMiddleware += (_, app) =>
            app.MapControllers();
    }
}
