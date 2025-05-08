using Microsoft.AspNetCore.Http;
using ProjectName.SharedKernel.WebApi.Modules.Default;

namespace EG.Shared.WebApi.Modules.Default.OpenTelemetry;

public static class OpenTelemetryHelpers
{
    public static bool FilterHealthEndpoint(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        if (path.Contains(HealthCheckModule.HealthCheckEndpoint))
            return false;
        return !path.Contains(HealthCheckModule.ReadyCheckEndpoint);

    }

    public static bool FilterSwaggerUi(HttpContext context)
    {
        return !context.Request.Path.Value?.Contains("/swagger") ?? true;
    }

    public static bool FilterMetricsEndpoint(HttpContext context)
    {
        return !context.Request.Path.Value?.Contains("/metrics") ?? true;
    }

    public static bool FilterPubSubSubscriberPath(HttpRequestMessage message)
    {
        // Filter outgoing calls to pubsub Subscriber path (as a lot of clutter in traces comes from google.pubsub.v1.Subscriber/Acknowledge and google.pubsub.v1.Subscriber/ModifyAckDeadline). This also catches StreamingPull, so the method FilterPubSubStreamingPull can be left out
        return !message.RequestUri?.AbsolutePath.StartsWith("/google.pubsub.v1.Subscriber/") ?? false;
    }
}
