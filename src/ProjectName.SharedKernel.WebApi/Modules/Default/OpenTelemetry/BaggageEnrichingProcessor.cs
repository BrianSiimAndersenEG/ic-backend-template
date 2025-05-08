using System.Diagnostics;
using OpenTelemetry;

namespace EG.Shared.WebApi.Modules.Default.OpenTelemetry;

public class BaggageEnrichingProcessor : BaseProcessor<Activity>
{
    public override void OnEnd(Activity activity)
    {
        foreach (var baggage in Baggage.GetBaggage())
        {
            activity.SetTag(baggage.Key, baggage.Value);
        }
    }
}
