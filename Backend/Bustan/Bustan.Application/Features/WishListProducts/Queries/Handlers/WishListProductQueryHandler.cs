using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Application.Features.WishListProducts.Queries.Handlers
{
    public class WishListProductQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInWishlistQuery, Response<bool>>
    {
        private readonly IUnitOfWorkService _unit;

        public WishListProductQueryHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<bool>> Handle(CheckProductInWishlistQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _unit.WishListProductService.CheckProductInWishlist(request);

            return Success(ifExist);
        }
    }
}
