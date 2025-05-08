using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var moduleName = builder.AddProject<ProjectName_ModuleName_Api>("ModuleName-Api")
    .WithEndpoint("http", endpoint => endpoint.IsProxied = false)
    .WithEndpoint("https", endpoint => endpoint.IsProxied = false);

builder.Build().Run();
