using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ProductRatingService : IProductRatingService
    {
        private readonly IUnitOfWorkRepository _unit;
        public ProductRatingService(IUnitOfWorkRepository unit)
        {
            _unit = unit;
        }
        public void UpdateAfterReviewApproved(Product product, int rating)
        {
            product.ReviewsCount += 1;

            product.AverageRating =
                ((product.AverageRating * (product.ReviewsCount - 1)) +
                rating) / product.ReviewsCount;

            _unit.ProductRepository.Update(product);
        }
        public void UpdateAfterReviewDeleted(Product product, int rating)
        {
            if (product.ReviewsCount <= 1)
            {
                product.ReviewsCount = 0;
                product.AverageRating = 0;
            }
            else
            {
                product.ReviewsCount -= 1;
                product.AverageRating =
                    ((product.AverageRating * (product.ReviewsCount + 1)) -
                    rating) / product.ReviewsCount;
            }

            _unit.ProductRepository.Update(product);
        }

    }
}
