using Microsoft.Extensions.DependencyInjection;
using Ranker.Application.Extensions.MediatR;

namespace Ranker.Application.Extensions.MediatR
{
    public static class MediatRDependenyExtension
    {
        public static void AddMediatR(this IServiceCollection services)
        {
            services.AddMediatR(config => config.RegisterServicesFromAssemblies(typeof(ApplicaitonAssembly).Assembly));
        }
    }
}
