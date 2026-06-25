using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ranker.Domain.Entities.Products;
using System.Data;

namespace Ranker.Infrastructure.Entities.Configurations.Products
{
    internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasMaxLength(255);

            builder.Property(x => x.Price).IsRequired().HasColumnType(nameof(SqlDbType.Money));
            builder.Property(x => x.Name).IsRequired().HasMaxLength(1024);
        }
    }
}
