

using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IProductRatingService
    {
        void UpdateAfterReviewApproved(Product product, int rating);
        void UpdateAfterReviewDeleted(Product product, int rating);
    }
}
