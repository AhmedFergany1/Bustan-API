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
        IRequestHandler<GetAdminProductPaginatedQuery, PaginatedResult<AdminProductListDto>>,
        IRequestHandler<GetPublicProductPaginatedQuery, PaginatedResult<UserProductListDto>>,
        IRequestHandler<GetAdminProductDetailsQuery, Response<AdminProductDetailsDto>>,
        IRequestHandler<GetPublicProductDetailsQuery, Response<UserProductDetailsDto>>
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

        public async Task<PaginatedResult<AdminProductListDto>> Handle(
            GetAdminProductPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedProducts = await _productService
                .GetAdminPaginatedAsync(request);

            return paginatedProducts;
        }

        public async Task<PaginatedResult<UserProductListDto>> Handle(
            GetPublicProductPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedProducts = await _productService
                .GetPublicPaginatedAsync(request);

            return paginatedProducts;
        }

        public async Task<Response<AdminProductDetailsDto>> Handle(
            GetAdminProductDetailsQuery request, CancellationToken cancellationToken)
        {
            var productAdminDto = await _productService
                .GetAdminProductDetailsAsync(request.Id);

            return Success(productAdminDto, 
                _stringLocalizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<UserProductDetailsDto>> Handle(
            GetPublicProductDetailsQuery request, CancellationToken cancellationToken)
        {
            var productPublicDto = await _productService
                .GetPublicProductDetailsAsync(request.Id);

            return Success(productPublicDto,
                _stringLocalizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
