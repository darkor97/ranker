using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Ranker.Infrastructure.Settings;

namespace Ranker.Presentation.Extensions.SwaggerExtensions
{
    public static class SwaggerExtensions
    {
        public static void AddSwaggerGen(this IServiceCollection services)
        {
            services.AddSwaggerGen(config =>
            {
                config.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme()
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow()
                        {
                            AuthorizationUrl = new Uri(Settings.AuthorizationUrl),
                            TokenUrl = new Uri(Settings.TokenUrl),
                            Scopes = new Dictionary<string, string>() { { Settings.ScopesKey, Settings.ScopesValue } }
                        }
                    },
                });
                config.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" }
                        },
                        new[] { "user_impersonation" }
                    }
                });
            });
        }

        public static void UseSwaggerUI(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(config =>
            {
                config.OAuthClientId(Settings.ClientId);
                config.OAuthUsePkce();
            });
        }
    }
}
