using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Reviews
{
    public partial class ReviewProfile
    {
        private void GetAllReviewsPaginatedMapping()
        {
            CreateMap<Review, ReviewAdminListDto>()
                .ForMember(des => des.ProductName, opt =>
                    opt.MapFrom(src => src.Product.Name))
                .ForMember(des => des.UserName, opt =>
                    opt.MapFrom(src => src.AppUser.UserName));
        }
    }
}

