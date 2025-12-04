using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Products.Queries.Handlers
{
    public class ProductQueryHandler : ResponseHandler,
        IRequestHandler<GetProductByIdQuery, Response<ProductDto>>,
        IRequestHandler<GetProductListPaginatedQuery, PaginatedResult<ProductDto>>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public ProductQueryHandler(
            IProductService productService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _productService = productService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var finalProductDto = await _productService
                .GetProductDtoByIdAsync(request.Id);

            if (finalProductDto == null)
                return NotFound<ProductDto>(_stringLocalizer[SharedResourceKeys.ProductNotFound]);

            return Success(finalProductDto);
        }

        public async Task<PaginatedResult<ProductDto>> Handle(GetProductListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedProducts = _productService
                .GetProductDtoPaginatedResponse(request);

            return await paginatedProducts;
        }
    }
}
