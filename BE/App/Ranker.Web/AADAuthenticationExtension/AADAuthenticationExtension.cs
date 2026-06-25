using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using static Ranker.Infrastructure.ActiveDirectoryExtensions.ActiveDirectoryConfiguration;

namespace Ranker.Web.JwtExtensions
{
    internal static class AADAuthenticationExtension
    {
        internal static void AddAADAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(ProvideActiveDirectoryConfiguration(), "AzureAd")
                .EnableTokenAcquisitionToCallDownstreamApi()
                .AddInMemoryTokenCaches();
        }
    }
}
