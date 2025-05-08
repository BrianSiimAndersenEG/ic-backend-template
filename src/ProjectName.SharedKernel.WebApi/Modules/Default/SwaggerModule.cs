using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;
public class SwaggerModule : Module
{
    public SwaggerModule()
    {
        ConfigureBuilderServices += (services, builder) =>
        {
            services
                .AddApiVersioning(options =>
                {
                    options.DefaultApiVersion = new ApiVersion(1);
                    options.ReportApiVersions = true;
                    options.AssumeDefaultVersionWhenUnspecified = true;
                    options.ApiVersionReader = new UrlSegmentApiVersionReader();
                })
                .AddMvc()
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'V";
                    options.SubstituteApiVersionInUrl = true;
                });
        };

        ConfigureApplicationMiddleware += (provider, application) =>
        {
            Console.WriteLine("Setting up Swagger");
            var apiVersionDescriptionProvider = provider.GetService<IApiVersionDescriptionProvider>();
            if (apiVersionDescriptionProvider == null) return;

            application
                .UseSwaggerUI(options =>
                {
                    apiVersionDescriptionProvider.ApiVersionDescriptions
                        .Select(apiVersionDescription => apiVersionDescription.GroupName)
                        .ToList()
                        .ForEach(groupName =>
                        {
                            options.SwaggerEndpoint($"/openapi/{groupName}.json", groupName.ToUpperInvariant());
                        });
                });
        };
    }
}
