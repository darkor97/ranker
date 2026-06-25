using MediatR;
using Ranker.Domain.Entities.Products;

namespace Ranker.Application.CQRS.Products.Queries.Basic
{
    public sealed record GetByIdQuery(Guid Id) : IRequest<Product>
    {
    }
}
