using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Reviews
{
    public partial class ReviewProfile
    {
        private void GetPublicReviewMapping()
        {
            CreateMap<Review, ReviewPublicDto>()
                .ForMember(des => des.UserName, opt =>
                    opt.MapFrom(src => src.AppUser.UserName));
        }
    }
}
