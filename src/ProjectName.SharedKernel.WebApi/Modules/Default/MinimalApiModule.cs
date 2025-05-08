using EG.Shared.WebApi.Modules.Base;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class MinimalApiModule : Module
{
    public MinimalApiModule()
    {
        ConfigureBuilderServices += (services, _)
            => services
                .AddEndpointsApiExplorer();

        ConfigureApplicationMiddleware += (provider, application) =>
        {
            Console.WriteLine("Minimal Api setup");
        };
    }
}
