using MediatR;
using Ranker.Application.CQRS.Products.Queries.Basic;
using Ranker.Domain.Abstractions.Repositories;

namespace Ranker.Application.CQRS.Products.Handlers.Queries.GetAll
{
    public class GetAllQueryHandler : IRequestHandler<GetAllQuery, IEnumerable<Guid>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Guid>> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            return await _productRepository.GetAllAsync();
        }
    }
}
