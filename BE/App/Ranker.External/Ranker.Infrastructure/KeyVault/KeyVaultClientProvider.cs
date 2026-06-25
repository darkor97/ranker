using Azure.Core;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using static Ranker.Infrastructure.Settings.InfrastructureConfiguration;

namespace Ranker.Infrastructure.KeyVault
{
    public static class KeyVaultClientProvider
    {
        public static SecretClient GetKeyVaultClient()
        {
            SecretClientOptions options = new SecretClientOptions()
            {
                Retry =
                {
                    Delay= TimeSpan.FromSeconds(2),
                    MaxDelay = TimeSpan.FromSeconds(16),
                    MaxRetries = 5,
                    Mode = RetryMode.Exponential
                 }
            };
            return new SecretClient(new Uri(Configuration["KeyVault:Uri"]!), new DefaultAzureCredential(), options);
        }
    }
}
