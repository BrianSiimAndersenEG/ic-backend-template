using EG.Shared.WebApi.Modules.Base;
using EG.Shared.WebApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class AzureAdModule : Module
{
    public AzureAdModule(IConfiguration configuration)
    {
        ConfigureBuilderServices += (services, _) =>
        {
            var azureAdSettings = configuration.GetSection("AppSettings:AzureAd").Get<AzureAdSettings>();
            if (azureAdSettings == null)
                throw new ArgumentException("AzureAd enabled, but no settings configured.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(configuration.GetSection("AppSettings:AzureAd"));
        };
    }
}
