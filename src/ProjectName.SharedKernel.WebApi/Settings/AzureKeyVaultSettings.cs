namespace EG.Shared.WebApi.Settings;

// ReSharper disable once ClassNeverInstantiated.Global - instantiated through configuration
public record AzureKeyVaultSettings(
        string VaultURI,
        string TenantId,
        string ClientId,
        string ClientSecret
        );
