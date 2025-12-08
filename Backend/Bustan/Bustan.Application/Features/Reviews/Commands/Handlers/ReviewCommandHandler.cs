

using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Reviews.Commands.Handlers
{
    public class ReviewCommandHandler : ResponseHandler,
        IRequestHandler<AddReviewCommand, Response<string>>,
        IRequestHandler<ApproveReviewCommand, Response<string>>,
        IRequestHandler<RejectReviewCommand, Response<string>>,
        IRequestHandler<DeleteReviewCommand, Response<string>>,
        IRequestHandler<EditReviewCommand, Response<string>>,
        IRequestHandler<HideReviewCommand, Response<string>>,
        IRequestHandler<SoftDeleteReviewCommand, Response<string>>
    {
        private readonly IReviewService _reviewService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public ReviewCommandHandler(
            IReviewService reviewService,
            IStringLocalizer<SharedResources> localizer)
        {
            _reviewService = reviewService;
            _localizer = localizer;
        }
        public async Task<Response<string>> Handle(
            AddReviewCommand request, CancellationToken cancellationToken)
        {
            string reviewId = await _reviewService
                .AddReviewAsync(request);

            return Created(reviewId, 
                _localizer[SharedResourceKeys.DataCreatedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            ApproveReviewCommand request, CancellationToken cancellationToken)
        {
            var reviewId = await _reviewService
                .ApproveReviewAsync(request.ReviewId);

            return Success(reviewId, 
                _localizer[SharedResourceKeys.OperationCompleted]);
        }

        public async Task<Response<string>> Handle(
            RejectReviewCommand request, CancellationToken cancellationToken)
        {
            var reviewId = await _reviewService
                .RejectReviewAsync(request.ReviewId);

            return Success(reviewId,
                _localizer[SharedResourceKeys.OperationCompleted]);
        }

        public async Task<Response<string>> Handle(
            DeleteReviewCommand request, CancellationToken cancellationToken)
        {
            await _reviewService
                .DeleteReviewAsync(request.ReviewId);

            return Success<string>("",
                _localizer[SharedResourceKeys.DataDeletedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            EditReviewCommand request, CancellationToken cancellationToken)
        {
            string reviewId = await _reviewService
                .EditReviewAsync(request);

            return Success(reviewId,
                _localizer[SharedResourceKeys.DataUpdatedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            HideReviewCommand request, CancellationToken cancellationToken)
        {
            await _reviewService
                .HideReviewAsync(request.ReviewId);

            return Success("",
                _localizer[SharedResourceKeys.DataHiddenSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteReviewCommand request, CancellationToken cancellationToken)
        {
            await _reviewService
                .SoftDeleteReviewAsync(request.ReviewId);

            return Success("",
                _localizer[SharedResourceKeys.DataDeletedSuccessfully]);
        }
    }
}
