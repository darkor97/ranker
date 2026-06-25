using Microsoft.Extensions.DependencyInjection;
using Ranker.Domain.Abstractions;
using Ranker.Domain.Abstractions.Repositories;
using Ranker.Infrastructure.Repositories.Products;
using Ranker.Infrastructure.UnitOfWorkImlementation;

namespace Ranker.Infrastructure.DependencyExtensions
{
    public static class InfrastructureDependencies
    {
        public static void RegisterInfrastructureDependencies(this IServiceCollection services)
        {
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}
