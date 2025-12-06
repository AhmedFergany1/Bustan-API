

using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Reviews
{
    public partial class ReviewProfile
    {
        private void AddReviewMapping()
        {
            CreateMap<AddReviewCommand, Review>();
        }
    }
}
