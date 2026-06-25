using Ranker.Domain.Abstractions;

namespace Ranker.Infrastructure.UnitOfWorkImlementation
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly RankerDbContext _dbContext;

        public UnitOfWork(RankerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
