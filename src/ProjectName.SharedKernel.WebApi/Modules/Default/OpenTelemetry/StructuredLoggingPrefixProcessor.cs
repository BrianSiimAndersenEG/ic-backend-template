using OpenTelemetry;
using OpenTelemetry.Logs;

namespace EG.Shared.WebApi.Modules.Default.OpenTelemetry;

/// <summary>
/// Because Datadog flattens all attribute arrays we need to group all structured logging attributes under "log" to avoid name collisions.
/// This should not be used once Datadog fixes the issue.
/// </summary>
public class StructuredLoggingPrefixProcessor : BaseProcessor<LogRecord>
{
    public override void OnEnd(LogRecord data)
    {
        if (data.Attributes is null)
            return;

        var attributes = new List<KeyValuePair<string, object?>>();

        foreach (var attribute in data.Attributes)
        {
            if (attribute.Key.StartsWith("{"))
            {
                attributes.Add(attribute);
            }
            else
            {
                attributes.Add(new KeyValuePair<string, object?>("log." + attribute.Key, attribute.Value));
            }
        }

        data.Attributes = attributes;
    }
}
