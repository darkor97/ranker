using MediatR;

namespace Ranker.Application.CQRS.Products.Queries.Basic
{
    public sealed record GetAllQuery() : IRequest<IEnumerable<Guid>>
    {
    }
}
