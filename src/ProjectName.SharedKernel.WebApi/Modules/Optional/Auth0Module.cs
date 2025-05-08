using EG.Shared.WebApi.Modules.Base;
using EG.Shared.WebApi.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ProjectName.SharedKernel.WebApi.Modules.Optional;

public class Auth0Module : Module
{
    public Auth0Module(IConfiguration configuration)
    {
        Disable();

        ConfigureBuilderServices += (services, _) =>
        {
            var auth0Settings = configuration.GetSection("AppSettings:Auth0").Get<Auth0Settings>();
            if (auth0Settings == null)
                throw new ArgumentException(
                    $"Auth0 enabled, but no settings configured. Required values are {nameof(Auth0Settings.Authority)} and {nameof(Auth0Settings.Audience)}");

            services.AddAuthentication()
                .AddJwtBearer("Auth0", options =>
                {
                    options.Authority = auth0Settings.Authority;
                    options.Audience = auth0Settings.Audience;
                    options.RequireHttpsMetadata = auth0Settings.RequireHttpsMetadata;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        RoleClaimType = auth0Settings.RoleClaimType,
                        NameClaimType = auth0Settings.NameClaimType
                    };
                });
        };
    }
}
