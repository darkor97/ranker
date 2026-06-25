using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using static Ranker.Infrastructure.KeyVault.KeyVaultClientProvider;
using static Ranker.Infrastructure.Settings.InfrastructureConfiguration;

namespace Ranker.Infrastructure.DependencyExtensions
{
    public static class DatabaseProvider
    {
        private const string _cacheKey = "AzureDatabase";

        private static readonly IMemoryCache _memoryCache = new MemoryCache(new MemoryCacheOptions());

        public static void RegisterDatabaseContext(this IServiceCollection services)
        {
            services.AddDbContext<RankerDbContext>(options =>
             {
                 options.UseSqlServer(GetConnectionString());
             });
        }

        private static string GetConnectionString()
        {
            if (!_memoryCache.TryGetValue<string>(_cacheKey, out var connectonString))
            {
                var connectionStringValue = GetKeyVaultClient().GetSecret(Configuration["KeyVaulySecretNames:AzureDatabase"]).Value.Value;
                _memoryCache.Set(
                    _cacheKey,
                    connectionStringValue,
                    new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(15))
                        .SetAbsoluteExpiration(TimeSpan.FromDays(1)));
                return connectionStringValue;
            }

            return connectonString!;
        }
    }
}
