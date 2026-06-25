using MediatR;
using Ranker.Application.CQRS.Products.Commands;
using Ranker.Domain.Abstractions;
using Ranker.Domain.Abstractions.Repositories;
using Ranker.Domain.Entities.Products;

namespace Ranker.Application.CQRS.Products.Handlers.Command.Create
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Product>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(IUnitOfWork unitOfWork, IProductRepository productRepository)
        {
            _unitOfWork = unitOfWork;
            _productRepository = productRepository;
        }

        public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var result = await _productRepository
                .InsertAsync(Product.CreateProduct(Guid.NewGuid(), request.Name, request.Price));

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
