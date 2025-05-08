using Azure.Identity;
using EG.Shared.WebApi.Modules.Base;
using EG.Shared.WebApi.Settings;
using Microsoft.Extensions.Configuration;

namespace ProjectName.SharedKernel.WebApi.Modules.Default;

public class AzureKeyVaultModule : Module
{
    public AzureKeyVaultModule(IConfiguration configuration)
    {
        ConfigureBuilderServices += (services, builder) =>
        {
            var azureKeyVaultSettings = configuration.GetSection("AppSettings:AzureKeyVault").Get<AzureKeyVaultSettings>();
            if (azureKeyVaultSettings == null)
            {
                throw new ArgumentException("AzureKeyVault enabled , but no settings configured.");
            }

            var azureKeyVaultUri = new Uri(azureKeyVaultSettings.VaultURI);

            var azureClientSecretCredential = new ClientSecretCredential(
                tenantId: azureKeyVaultSettings.TenantId,
                clientId: azureKeyVaultSettings.ClientId,
                clientSecret: azureKeyVaultSettings.ClientSecret
                );

            builder.Configuration.AddAzureKeyVault(azureKeyVaultUri, azureClientSecretCredential);
        };
    }
}
