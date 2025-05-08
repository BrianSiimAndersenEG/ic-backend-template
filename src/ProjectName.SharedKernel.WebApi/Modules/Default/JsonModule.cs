using System.Text.Json;
using System.Text.Json.Serialization;
using EG.Shared.WebApi.Modules.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class JsonModule : Module
{
    public JsonModule()
    {
        ConfigureBuilderServices += (services, _) =>
        {
            var jOptionsMvc = new JsonOptions
            {
                JsonSerializerOptions =
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                }
            };

            var jOptionsHttp = new Microsoft.AspNetCore.Http.Json.JsonOptions
            {
                SerializerOptions =
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                }
            };

            services.AddSingleton(Options.Create(jOptionsMvc));
            services.AddSingleton(Options.Create(jOptionsMvc.JsonSerializerOptions));

            services.AddSingleton(Options.Create(jOptionsHttp));
            services.AddSingleton(Options.Create(jOptionsHttp.SerializerOptions));
        };
    }
}
