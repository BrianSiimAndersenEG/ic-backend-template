using Asp.Versioning;
using ProjectName.ModuleName.Api.Endpoints.Versions;

namespace ProjectName.ModuleName.Api.Endpoints;

public static class ApiEndpoints
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1))
            .ReportApiVersions()
            .Build();

        var versionedGroup = app.MapGroup("api/v{apiVersion:ApiVersion}")
            .WithApiVersionSet(apiVersionSet);

        versionedGroup.RegisterHelloWorldEndpointsV1(app.Configuration);
    }
}
