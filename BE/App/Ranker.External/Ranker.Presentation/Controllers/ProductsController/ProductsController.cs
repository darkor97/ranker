using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ranker.Application.CQRS.Products.Commands;
using Ranker.Application.CQRS.Products.Queries.Basic;
using Ranker.Domain.Entities.Products;
using Ranker.Presentation.Extensions.Exceptions;
using Ranker.Presentation.Models.Products;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace Ranker.Presentation.Controllers.ProductsController
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public sealed class ProductsController : ControllerBase
    {
        private readonly ISender _sender;

        public ProductsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var query = new GetAllQuery();
            IEnumerable<Guid> allProductIds = Enumerable.Empty<Guid>();

            try
            {
                allProductIds = await _sender.Send(query);
            }
            catch (Exception ex)
            {
                return StatusCode(Status500InternalServerError, ex.GetApiExceptionMessage());
            }

            if (allProductIds.Any() != true)
            {
                return StatusCode(Status404NotFound, allProductIds);
            }

            return StatusCode(Status200OK, allProductIds);
        }

        [HttpPost]
        [Route("/create")]
        public async Task<IActionResult> CreateProductAsync([FromBody] ProductRequest request)
        {
            var command = new CreateProductCommand(request.Name, request.Price);
            Product product;

            try
            {
                product = await _sender.Send(command);
            }
            catch (Exception ex)
            {
                return StatusCode(Status500InternalServerError, ex.GetApiExceptionMessage());
            }

            return StatusCode(Status200OK, product);
        }


        [HttpGet]
        [Route("/{id:guid}")]
        public async Task<IActionResult> GetProductAsync(Guid id)
        {
            var query = new GetByIdQuery(id);
            Product? product;

            try
            {
                product = await _sender.Send(query);
            }
            catch (Exception ex)
            {
                return StatusCode(Status500InternalServerError, ex.GetApiExceptionMessage());
            }

            if (product is null)
            {
                return StatusCode(Status404NotFound, $"No entity for {nameof(id)} = {id}");
            }

            return StatusCode(Status200OK, product);
        }
    }
}
