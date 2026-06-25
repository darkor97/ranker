using Microsoft.EntityFrameworkCore;
using Ranker.Domain.Abstractions.Repositories;
using Ranker.Domain.Entities.Products;

namespace Ranker.Infrastructure.Repositories.Products
{
    public sealed class ProductRepository : IProductRepository
    {
        private readonly RankerDbContext _dbContext;

        public ProductRepository(RankerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Guid>> GetAllAsync()
        {
            return await _dbContext.Products
                .Select(x => x.Id)
                .ToArrayAsync();
        }

        public async Task<Product> InsertAsync(Product product)
        {
            await _dbContext.Products
                .AddAsync(product);

            return product;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Products
                .FindAsync(id);
        }
    }
}
