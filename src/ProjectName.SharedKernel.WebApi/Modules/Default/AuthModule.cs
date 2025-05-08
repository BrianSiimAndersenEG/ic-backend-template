using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class AuthModule : Module
{
    public AuthModule()
    {
        ConfigureBuilderServices += (services, _) =>
        {
            services
                .AddAuthorizationBuilder()
                .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                    .RequireAssertion(context =>
                    {
                        var httpContext = context.Resource as HttpContext;
                        if (httpContext != null && (httpContext.Request.Path.StartsWithSegments("/openapi") || httpContext.Request.Path.StartsWithSegments("/swagger")))
                        {
                            // Allow anonymous access to Swagger
                            return true;
                        }
                        // Require authenticated user for other requests
                        return context.User.Identity?.IsAuthenticated == true;
                    })
                    .Build());
        };

        ConfigureApplicationMiddleware += (provider, app) =>
        {
            app
                .UseAuthentication()
                .UseAuthorization();
        };
    }
}
