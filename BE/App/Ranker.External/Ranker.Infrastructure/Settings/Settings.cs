using Azure.Security.KeyVault.Secrets;
using static Ranker.Infrastructure.KeyVault.KeyVaultClientProvider;

namespace Ranker.Infrastructure.Settings
{
    public static class Settings
    {
        private static SecretClient _secretClient = GetKeyVaultClient();

        #region AAD Settings
        public static string AuthorizationUrl => _secretClient.GetSecret("AuthorizationUrl").Value.Value;

        public static string TokenUrl => _secretClient.GetSecret("TokenUrl").Value.Value;

        public static string ScopesKey => _secretClient.GetSecret("Scopes-Key").Value.Value;

        public static string ScopesValue => _secretClient.GetSecret("Scopes-Value").Value.Value;

        public static string ClientId => _secretClient.GetSecret("ClientId").Value.Value;

        #endregion
    }
}