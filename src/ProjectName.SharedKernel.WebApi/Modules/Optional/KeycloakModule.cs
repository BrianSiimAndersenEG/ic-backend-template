using EG.Shared.WebApi.Modules.Base;
using EG.Shared.WebApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Optional;

public class KeycloakModule : Module
{
    public KeycloakModule(IConfiguration configuration)
    {
        Disable();

        ConfigureBuilderServices += (services, _) =>
        {
            var keycloakSettings = configuration.GetSection("AppSettings:Keycloak").Get<KeycloakSettings>();
            if (keycloakSettings == null)
                throw new ArgumentException("Keycloak enabled, but no settings configured.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer("Keycloak", options =>
                {
                    options.Authority = keycloakSettings.Authority;
                    options.Audience = keycloakSettings.Audience;
                });
        };
    }
}
