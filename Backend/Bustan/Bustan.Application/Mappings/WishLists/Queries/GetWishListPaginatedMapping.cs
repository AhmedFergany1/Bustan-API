using Bustan.Application.Features.WishListProducts.Queries.Results;
using Bustan.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Application.Mappings.WishLists
{
    public partial class WishListProfile
    {
        private void GetWishListPaginatedMapping()
        {
            CreateMap<WishlistProduct, WishlistItemDto>()
                .ForMember(
                    dest => dest.WishlistId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.AddedAt,
                    opt => opt.MapFrom(src => src.AddedAt))
                .ForMember(
                    dest => dest.ProductDto,
                    opt => opt.MapFrom(src => src.Product));
        }
    }
}

