namespace ProjectName.ModuleName.Api.Endpoints.Versions;

public static class EndpointsV1
{
    public static void RegisterHelloWorldEndpointsV1(
        this IEndpointRouteBuilder routerBuilder,
        IConfiguration configuration
    )
    {
        RouteGroupBuilder endpointGroupV1 = routerBuilder.MapGroup("helloworld")
            .MapToApiVersion(1);

        endpointGroupV1.MapGet("", () => Results.Ok("Hello World!"))
            .WithName("Hello World v1")
            // .RequireAuthorization()
            .AllowAnonymous();
    }
}
