using Ranker.Domain.Primitives;

namespace Ranker.Domain.Entities.Products
{
    public class Product : Entity
    {
        public string Name { get; private set; } = default!;

        public decimal Price { get; private set; }

        private Product()
        {
        }

        private Product(Guid id, string name, decimal price)
            : base(id)
        {
            Name = name;
            Price = price;
        }

        public static Product CreateProduct(Guid id, string name, decimal price)
        {
            return new Product(id, name, price);
        }
    }
}
