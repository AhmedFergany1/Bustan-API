using AutoMapper;

namespace Bustan.Application.Mappings.Reviews
{
    public partial class ReviewProfile : Profile
    {
        public ReviewProfile()
        {
            AddReviewMapping();
            GetAllReviewsPaginatedMapping();
            GetAdminReviewDetailsMapping();
            GetPublicReviewMapping();
        }
    }
}
