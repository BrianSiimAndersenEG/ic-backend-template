namespace EG.Shared.WebApi.Settings;

// ReSharper disable once ClassNeverInstantiated.Global - instantiated through configuration
public record AzureAdSettings(string Instance, string TenantId, string ClientId);
