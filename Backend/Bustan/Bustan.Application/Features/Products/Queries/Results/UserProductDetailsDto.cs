using Bustan.Application.Features.Reviews.Queries.Results;


namespace Bustan.Application.Features.Products.Queries.Results
{
    public class UserProductDetailsDto : BaseProductDetailsDto
    {
        public List<ReviewPublicDto> Reviews { get; set; } = new();

    }
}
