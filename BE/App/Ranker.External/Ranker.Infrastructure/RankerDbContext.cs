using Microsoft.EntityFrameworkCore;
using Ranker.Domain.Entities.Products;

namespace Ranker.Infrastructure
{
    public sealed class RankerDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public RankerDbContext(DbContextOptions options)
            : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        }
    }
}
