using System;
using System.Configuration;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace ContosoUniversity.Services
{
    /// <summary>
    /// Service for retrieving secrets from Azure Key Vault using Managed Identity (DefaultAzureCredential).
    /// </summary>
    public static class KeyVaultService
    {
        private static SecretClient _client;
        private static readonly object _lock = new object();

        private static SecretClient GetClient()
        {
            if (_client == null)
            {
                lock (_lock)
                {
                    if (_client == null)
                    {
                        var keyVaultUri = ConfigurationManager.AppSettings["KeyVaultUri"];
                        if (string.IsNullOrWhiteSpace(keyVaultUri))
                        {
                            throw new InvalidOperationException(
                                "KeyVaultUri is not configured in appSettings. " +
                                "Add <add key=\"KeyVaultUri\" value=\"https://your-vault-name.vault.azure.net/\" /> to Web.config.");
                        }

                        _client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
                    }
                }
            }

            return _client;
        }

        /// <summary>
        /// Retrieves a secret value from Azure Key Vault by name.
        /// </summary>
        public static string GetSecret(string secretName)
        {
            try
            {
                var client = GetClient();
                KeyVaultSecret secret = client.GetSecret(secretName);
                return secret.Value;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to retrieve secret '{secretName}' from Azure Key Vault. " +
                    "Ensure the Key Vault URI is correct and the application identity has 'Key Vault Secrets User' role.", ex);
            }
        }
    }
}
