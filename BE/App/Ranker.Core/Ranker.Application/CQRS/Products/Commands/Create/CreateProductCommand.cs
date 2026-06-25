using MediatR;
using Ranker.Domain.Entities.Products;

namespace Ranker.Application.CQRS.Products.Commands
{
    public sealed record CreateProductCommand(string Name, decimal Price) : IRequest<Product>
    {
    }
}
