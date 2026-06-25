using MediatR;
using Ranker.Application.CQRS.Products.Queries.Basic;
using Ranker.Domain.Abstractions.Repositories;
using Ranker.Domain.Entities.Products;

namespace Ranker.Application.CQRS.Products.Handlers.Queries.GetById
{
    public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, Product?>
    {
        private readonly IProductRepository _productRepository;

        public GetByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Product?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _productRepository.GetByIdAsync(request.Id);
            return result;
        }
    }
}
