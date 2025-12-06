using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Reviews
{
    public partial class ReviewProfile
    {
        private void GetAdminReviewDetailsMapping()
        {
            CreateMap<Review, ReviewAdminDetailsDto>()
                .ForMember(des => des.ProductName, opt =>
                    opt.MapFrom(src => src.Product.Name))
                .ForMember(des => des.UserName, opt =>
                    opt.MapFrom(src => src.AppUser.UserName))
                .ForMember(des => des.UserEmail, opt =>
                    opt.MapFrom(src => src.AppUser.Email));
        }
    }
}

