using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Features.Reviews.Enums;
using Bustan.Application.Features.Reviews.Queries.Models;
using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using Bustan.Domain.Enums;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IProductRatingService _productRatingService;

        public ReviewService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            ICurrentUserService currentUserService,
            IProductRatingService productRatingService)
        {
            _unit = unit;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _productRatingService = productRatingService;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.ReviewRepository
                .IsExistByIdAsync(id);
        }

        public async Task<string> AddReviewAsync(AddReviewCommand command)
        {
            var userId = _currentUserService.UserId;

            var hasDeliveredOrder = await _unit.OrderRepository
                .FindAsync(o => o.AppUserId == userId &&
                    o.Status == OrderStatus.Delivered && 
                    o.OrderItems.Any(oi => oi.ProductId == command.ProductId)
                ) ?? throw new BadRequestException(
                    SharedResourceKeys.DeliveryOrderReviewInvalid);

            var review = _mapper.Map<Review>(command);
            review.AppUserId = userId;

            await _unit.ReviewRepository.AddAsync(review);
            await _unit.CompleteAsync();

            return review.Id;
        }

        public async Task<string> ApproveReviewAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == reviewId, ["Product"]) ?? 
                    throw new NotFoundException("Review", reviewId);

            switch (review.Status)
            {
                case ReviewStatus.Pending:
                case ReviewStatus.Hidden:
                    review.Status = ReviewStatus.Approved;

                    _unit.ReviewRepository.Update(review);

                    _productRatingService
                        .UpdateAfterReviewApproved(review.Product, review.Rating);
                    break;

                case ReviewStatus.Approved:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewAlreadyApproved);

                case ReviewStatus.Rejected:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewRejectedCannotBeApproved);
            }

            await _unit.CompleteAsync();

            return review.Id;
        }

        public async Task<string> RejectReviewAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .GetByIdAsync(reviewId) ??
                    throw new NotFoundException("Review", reviewId);

            switch (review.Status)
            {
                case ReviewStatus.Pending:
                    review.Status = ReviewStatus.Rejected;
                    _unit.ReviewRepository.Update(review);
                    await _unit.CompleteAsync();
                    return review.Id;

                case ReviewStatus.Approved:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewAlreadyApproved);

                case ReviewStatus.Hidden:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewHiddenCannotBeRejected);

                case ReviewStatus.Rejected:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewAlreadyRejected);

                default:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewInvalidState);
            }
        }

        public async Task DeleteReviewAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == reviewId, ["Product"]) ??
                    throw new NotFoundException("Review", reviewId);

            switch(review.Status)
            {
                case ReviewStatus.Approved:

                    _productRatingService.UpdateAfterReviewDeleted(
                            review.Product, review.Rating);
                    break;

                case ReviewStatus.Pending:
                case ReviewStatus.Rejected:
                case ReviewStatus.Hidden:
                    break;

                default:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewInvalidState);
            }

            _unit.ReviewRepository.Delete(review);
            await _unit.CompleteAsync();
        }
        public async Task SoftDeleteReviewAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == reviewId, ["Product"]) ??
                    throw new NotFoundException("Review", reviewId);

            switch(review.Status)
            {
                case ReviewStatus.Approved:

                    _productRatingService.UpdateAfterReviewDeleted(
                            review.Product, review.Rating);
                    break;

                case ReviewStatus.Pending:
                case ReviewStatus.Rejected:
                case ReviewStatus.Hidden:
                    break;

                default:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewInvalidState);
            }

            review.IsDeleted = true;
            _unit.ReviewRepository.Update(review);
            await _unit.CompleteAsync();
        }
        
        public async Task HideReviewAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == reviewId, ["Product"]) ??
                    throw new NotFoundException("Review", reviewId);

            switch(review.Status)
            {
                case ReviewStatus.Approved:
                    review.Status = ReviewStatus.Hidden;
                    _productRatingService.UpdateAfterReviewDeleted(
                            review.Product, review.Rating);
                    break;

                case ReviewStatus.Pending:
                    review.Status = ReviewStatus.Hidden;
                    break;

                case ReviewStatus.Rejected:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewRejectedCannotBeHidden);
                
                case ReviewStatus.Hidden:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewAlreadyHidden);

                default:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewInvalidState);
            }

            _unit.ReviewRepository.Update(review);
            await _unit.CompleteAsync();
        }

        public async Task<string> EditReviewAsync(EditReviewCommand command)
        {
            var userId = _currentUserService.UserId;

            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == command.ReviewId &&
                    r.AppUserId == userId) ??
                    throw new NotFoundException("Review", command.ReviewId);

            switch (review.Status)
            {
                case ReviewStatus.Pending:
                case ReviewStatus.Hidden:
                    review.Rating = command.NewRating;
                    review.Comment = command.NewComment;
                    review.Status = ReviewStatus.Pending;
                    review.EditedAt = DateTime.UtcNow;
                    break;

                case ReviewStatus.Approved:
                    _productRatingService.UpdateAfterReviewDeleted(
                        review.Product, review.Rating);

                    review.Rating = command.NewRating;
                    review.Comment = command.NewComment;
                    review.Status = ReviewStatus.Pending;
                    review.EditedAt = DateTime.UtcNow;
                    break;

                case ReviewStatus.Rejected:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewRejectedCannotBeEdited);

                default:
                    throw new BadRequestException(
                        SharedResourceKeys.ReviewInvalidState);
            }

            _unit.ReviewRepository.Update(review);
            await _unit.CompleteAsync();

            return review.Id;
        }

        public async Task<PaginatedResult<ReviewAdminListDto>> GetReviewsPaginatedResultAsync(
            GetAdminReviewsPaginatedQuery request)
        {
            IQueryable<Review> query = _unit.ReviewRepository
                .FindAllAsQuarable(includes: ["Product", "AppUser"]);

            if (request.Status.HasValue)
                query = query.Where(r => r.Status == request.Status);

            if (!string.IsNullOrEmpty(request.ProductId))
                query = query.Where(r => r.ProductId == request.ProductId);

            if (!string.IsNullOrEmpty(request.UserId))
                query = query.Where(r => r.AppUserId == request.UserId);

            if (request.FromDate.HasValue)
                query = query.Where(r => r.CreatedAt >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(r => r.CreatedAt <= request.ToDate);

            query = (request.SortField, request.SortDirection) switch
            {
                (ReviewSortField.Rating, SortDirection.Asc)
                    => query.OrderBy(r => r.Rating),

                (ReviewSortField.Rating, SortDirection.Desc)
                    => query.OrderByDescending(r => r.Rating),

                (_, SortDirection.Asc)
                    => query.OrderBy(r => r.CreatedAt),

                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            return await query
                .ProjectTo<ReviewAdminListDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(
                    request.PageNumber,
                    request.PageSize
                );
        }
    
        public async Task<ReviewAdminDetailsDto> GetReviewAdminDetailsByIdAsync(string reviewId)
        {
            var review = await _unit.ReviewRepository
                .FindAsync(r => r.Id == reviewId,
                    includes: ["Product", "AppUser"]) ??
                        throw new NotFoundException("Review", reviewId);

            var dto = _mapper.Map<ReviewAdminDetailsDto>(review);
            return dto;
        }

    }
}
