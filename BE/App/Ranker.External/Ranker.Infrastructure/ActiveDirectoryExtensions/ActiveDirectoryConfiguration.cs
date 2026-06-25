using Microsoft.Extensions.Configuration;
using static Ranker.Infrastructure.KeyVault.KeyVaultClientProvider;
using static Ranker.Infrastructure.Settings.InfrastructureConfiguration;

namespace Ranker.Infrastructure.ActiveDirectoryExtensions
{
    public static class ActiveDirectoryConfiguration
    {
        public static ConfigurationManager ProvideActiveDirectoryConfiguration()
        {
            var aadConfiguration = new ConfigurationManager();

            aadConfiguration.PopulateFromKeyVault();

            return aadConfiguration;
        }

        private static void PopulateFromKeyVault(this ConfigurationManager configurationManager)
        {
            var requiredSettingNames = Configuration.GetSection("KeyVaulySecretNames:AzureAd").GetChildren().AsEnumerable().Select(x => x.Key);

            configurationManager.AddInMemoryCollection(CreateSettingPairs(requiredSettingNames));
        }

        private static IEnumerable<KeyValuePair<string, string?>>? CreateSettingPairs(IEnumerable<string> settingNames)
        {
            var client = GetKeyVaultClient();

            var settingCollection = Enumerable.Empty<KeyValuePair<string, string?>>();

            foreach (var settingName in settingNames)
            {
                var secretSetting = client.GetSecret(settingName).Value;
                settingCollection = settingCollection.Append(new KeyValuePair<string, string?>($"AzureAd:{settingName.Replace("-", ":")}", secretSetting.Value));
            }

            return settingCollection;
        }
    }
}
