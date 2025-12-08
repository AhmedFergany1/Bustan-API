

using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Features.Reviews.Queries.Models;
using Bustan.Application.Features.Reviews.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IReviewService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> AddReviewAsync(AddReviewCommand command);
        Task<string> ApproveReviewAsync(string reviewId);
        Task<string> RejectReviewAsync(string reviewId);
        Task HideReviewAsync(string reviewId);
        Task DeleteReviewAsync(string reviewId);
        Task SoftDeleteReviewAsync(string reviewId);
        Task<string> EditReviewAsync(EditReviewCommand command);
        Task<PaginatedResult<ReviewAdminListDto>> GetReviewsPaginatedResultAsync(
            GetAdminReviewsPaginatedQuery request);
        Task<ReviewAdminDetailsDto> GetReviewAdminDetailsByIdAsync(string reviewId);
    }
}
