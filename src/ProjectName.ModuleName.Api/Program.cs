using ProjectName.ModuleName.Api.Endpoints;
using ProjectName.SharedKernel.WebApi;

var builder = new Builder(typeof(Program).Assembly, "FoundationChatBotApi");

var webApp = builder
    .WithOptions(options =>
    {
        options.AzureKeyVaultModule.Disable();
        options.AuthModule.Disable();
    })
    .ConfigureBuilderServices((collection, appBuilder) =>
    {
        // appBuilder.Services.AddAzureADAuthorization();
        appBuilder.Services.AddCors(options => options.AddPolicy(
            "CorsPolicyName",
            policyBuilder =>
            {
                // var corsOptions = builder.Configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>();
                policyBuilder
                    // .WithOrigins([.. corsOptions?.Origins ?? [], "null"])
                    .AllowCredentials()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithExposedHeaders("Content-Disposition") // To allow FE to sniff on filename
                    ;
            }
        ));
    })
    .ConfigureApplicationMiddleware((provider, app) =>
    {
        app.MapApiEndpoints();
        app.UseCors("CorsPolicyName");
    })
    .Build(args);

await webApp.RunAsync();
// var builder = WebApplication.CreateBuilder(args);
//
// // Add services to the container.
// // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
//
// var app = builder.Build();
//
// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }
//
// app.UseHttpsRedirection();
//
// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };
//
// app.MapGet("/weatherforecast", () =>
//     {
//         var forecast = Enumerable.Range(1, 5).Select(index =>
//                 new WeatherForecast
//                 (
//                     DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//                     Random.Shared.Next(-20, 55),
//                     summaries[Random.Shared.Next(summaries.Length)]
//                 ))
//             .ToArray();
//         return forecast;
//     })
//     .WithName("GetWeatherForecast");
//
// app.Run();
//
// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
