using Ranker.Domain.Entities.Products;

namespace Ranker.Domain.Abstractions.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Guid>> GetAllAsync();

        Task<Product> InsertAsync(Product product);

        Task<Product?> GetByIdAsync(Guid id);
    }
}
