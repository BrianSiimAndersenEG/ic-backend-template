using EG.Shared.WebApi.Modules.Base;
using EG.Shared.WebApi.Modules.Default.OpenTelemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

/// <summary>
/// Module for configuring OpenTelemetry in the application.
/// </summary>
public class OpenTelemetryModule : Module
{
    // List of endpoint filters to be applied to the ASP.NET Core instrumentation.
    private static readonly List<Func<HttpContext, bool>> AspNeCoreInstrumentationFilters =
    [
        OpenTelemetryHelpers.FilterHealthEndpoint,
        OpenTelemetryHelpers.FilterSwaggerUi,
        OpenTelemetryHelpers.FilterMetricsEndpoint
    ];

    private Action<TracerProviderBuilder> _tracingConfiguration = _ => { };
    private Action<OpenTelemetryLoggerOptions> _loggingConfiguration = _ => { };
    private Action<MeterProviderBuilder> _metricsConfiguration = _ => { };
    private Action<ResourceBuilder> _resourceConfiguration = _ => { };

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenTelemetryModule"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public OpenTelemetryModule(IConfiguration configuration)
    {
        ConfigureBuilderServices += (services, builder) =>
        {
            var serviceName = configuration["ServiceName"] ??
                              throw new InvalidOperationException("ServiceName not configured");
            var serviceVersion = configuration.GetSection("AppSettings:Ops:Version").Value!;
            var environment = configuration.GetSection("AppSettings:Environment").Value!;
            var endpoint = new Uri(configuration.GetSection("OpenTelemetry:Endpoint").Value!);


            var resourceBuilder = ResourceBuilder.CreateDefault()
                .AddCustomResource(resourceBuilder =>
                {
                    resourceBuilder
                        .AddContainerDetector()
                        .AddEnvironmentVariableDetector()
                        .AddAttributes([
                            new KeyValuePair<string, object>("env", environment),
                            new KeyValuePair<string, object>("deployment.environment", environment)
                        ])
                        .AddService(serviceName, serviceVersion: serviceVersion);
                }, _resourceConfiguration);


            builder.Logging.AddOpenTelemetry(options =>
            {
                options.SetResourceBuilder(resourceBuilder);

                options.AddCustomLogging(loggerOptions => { loggerOptions.IncludeScopes = true; },
                        _loggingConfiguration)
                    .AddProcessor(new StructuredLoggingPrefixProcessor())
                    .AddOtlpExporter(exporterOptions =>
                    {
                        exporterOptions.ExportProcessorType = ExportProcessorType.Batch;
                        exporterOptions.Endpoint = endpoint;
                    });
            });

            services
                .AddOpenTelemetry()
                .WithMetrics(meterProviderBuilder =>
                {
                    meterProviderBuilder.SetResourceBuilder(resourceBuilder);

                    meterProviderBuilder.AddCustomMetrics(metricsBuilder =>
                        {
                            metricsBuilder.AddAspNetCoreInstrumentation()
                                .AddHttpClientInstrumentation()
                                .AddRuntimeInstrumentation();
                        }, _metricsConfiguration)
                        .AddOtlpExporter((options, readerOptions) =>
                        {
                            readerOptions.TemporalityPreference = MetricReaderTemporalityPreference.Delta;
                            options.ExportProcessorType = ExportProcessorType.Batch;
                            options.Endpoint = endpoint;
                        });
                })
                .WithTracing(tracerProviderBuilder =>
                {
                    tracerProviderBuilder.SetResourceBuilder(resourceBuilder);

                    tracerProviderBuilder.AddCustomTracing(tracingBuilder =>
                        {
                            tracingBuilder.AddAspNetCoreInstrumentation(x =>
                                {
                                    x.RecordException = true;
                                    x.Filter = (context) =>
                                    {
                                        foreach (var filter in AspNeCoreInstrumentationFilters)
                                        {
                                            return filter(context);
                                        }

                                        return true;
                                    };
                                })
                                .AddHttpClientInstrumentation(x =>
                                {
                                    x.RecordException = true;
                                    x.FilterHttpRequestMessage = OpenTelemetryHelpers.FilterPubSubSubscriberPath;
                                });
                        }, _tracingConfiguration)
                        .AddProcessor<BaggageEnrichingProcessor>()
                        .AddOtlpExporter(options =>
                        {
                            options.ExportProcessorType = ExportProcessorType.Batch;
                            options.Endpoint = endpoint;
                        });
                });
        };

        ConfigureApplicationMiddleware += (provider, app) => { };
    }

    /// <summary>
    /// Adds an endpoint filter to the list of filters applied to the ASP.NET Core instrumentation.
    /// </summary>
    /// <param name="filter">The filter function to add.</param>
    /// <param name="overrideFilters">If true, existing filters will be cleared before adding the new filter.</param>
    public void AddAspNeCoreInstrumentationFilters(Func<HttpContext, bool> filter, bool overrideFilters = false)
    {
        if (overrideFilters)
        {
            AspNeCoreInstrumentationFilters.Clear();
        }

        AspNeCoreInstrumentationFilters.Add(filter);
    }


    /// <summary>
    /// Adds custom tracing configuration.
    /// </summary>
    /// <param name="configureTracing">The tracing configuration action.</param>
    public void AddCustomTracing(Action<TracerProviderBuilder> configureTracing)
    {
        var currentConfiguration = _tracingConfiguration;
        _tracingConfiguration = tracerProviderBuilder =>
        {
            currentConfiguration(tracerProviderBuilder);
            configureTracing(tracerProviderBuilder);
        };
    }

    /// <summary>
    /// Adds custom logging configuration.
    /// </summary>
    /// <param name="configureLogging">The logging configuration action.</param>
    public void AddCustomLogging(Action<OpenTelemetryLoggerOptions> configureLogging)
    {
        var currentConfiguration = _loggingConfiguration;
        _loggingConfiguration = openTelemetryLoggerOptions =>
        {
            currentConfiguration(openTelemetryLoggerOptions);
            configureLogging(openTelemetryLoggerOptions);
        };
    }

    /// <summary>
    /// Adds custom metrics configuration.
    /// </summary>
    /// <param name="configureMetrics">The metrics configuration action.</param>
    public void AddCustomMetrics(Action<MeterProviderBuilder> configureMetrics)
    {
        var currentConfiguration = _metricsConfiguration;
        _metricsConfiguration = meterProviderBuilder =>
        {
            currentConfiguration(meterProviderBuilder);
            configureMetrics(meterProviderBuilder);
        };
    }

    /// <summary>
    /// Adds custom resource configuration.
    /// </summary>
    /// <param name="configureResource">The resource configuration action.</param>
    public void AddCustomResource(Action<ResourceBuilder> configureResource)
    {
        var currentConfiguration = _resourceConfiguration;
        _resourceConfiguration = resourceBuilder =>
        {
            currentConfiguration(resourceBuilder);
            configureResource(resourceBuilder);
        };
    }
}

internal static class TracerProviderBuilderExtensions
{
    public static TracerProviderBuilder AddCustomTracing(this TracerProviderBuilder builder,
        Action<TracerProviderBuilder> configureTracing, Action<TracerProviderBuilder> configureCustomTracing)
    {
        configureTracing(builder);
        configureCustomTracing(builder);
        return builder;
    }
}

internal static class OpenTelemetryLoggerOptionsExtensions
{
    public static OpenTelemetryLoggerOptions AddCustomLogging(this OpenTelemetryLoggerOptions options,
        Action<OpenTelemetryLoggerOptions> configureLogging, Action<OpenTelemetryLoggerOptions> configureCustomLogging)
    {
        configureLogging(options);
        configureCustomLogging(options);
        return options;
    }
}

internal static class MeterProviderBuilderExtensions
{
    public static MeterProviderBuilder AddCustomMetrics(this MeterProviderBuilder builder,
        Action<MeterProviderBuilder> configureMetrics, Action<MeterProviderBuilder> configureCustomMetrics)
    {
        configureMetrics(builder);
        configureCustomMetrics(builder);
        return builder;
    }
}

internal static class ResourceBuilderExtensions
{
    public static ResourceBuilder AddCustomResource(this ResourceBuilder builder,
        Action<ResourceBuilder> configureResource, Action<ResourceBuilder> configureCustomResource)
    {
        configureResource(builder);
        configureCustomResource(builder);
        return builder;
    }
}
