using Bustan.Application.AI.Analysis.IServices;
using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.AI.RAG.Models;
using Bustan.Application.Common.Bases;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.AI.RAG.Handlers
{
    public class UserChatHandler : ResponseHandler,
        IRequestHandler<SendChatMessageQuery, Response<string>>,
        IRequestHandler<GetUserChatMessageQuery, Response<List<ChatMessageDto>>>,
        IRequestHandler<DeleteUserMessageCommand, Response<string>>
    {
        private readonly IUserHistoryService _userHistory;
        private readonly IAIService _ai;
        private readonly IRagService _ragService;
        private readonly IProductService _productService;
        private readonly IProductSyncService _sync;
        private readonly IStringLocalizer<SharedResources> _loc;
        public UserChatHandler(
            IUserHistoryService userHistory,
            IAIService ai, IRagService ragService,
            IProductService productService, IProductSyncService sync,
            IStringLocalizer<SharedResources> loc)
        {
            _userHistory = userHistory;
            _ai = ai;
            _ragService = ragService;
            _productService = productService;
            _sync = sync;
            _loc = loc;
        }
        public async Task<Response<string>> Handle(
            SendChatMessageQuery request, CancellationToken cancellationToken)
        {
            var chatMessagesDto = await _userHistory
                .AddUserHistoryAsync(request.Message);

            var intentDto = await _ai.ExtractIntentAsync(chatMessagesDto);

            var q = BuildQueryFromIntent(intentDto);
            var candidates = await _ragService
                .SemanticSearchAsync(q, topK: 10);

            var available = new List<ProductRagDto>();
            foreach (var p in candidates)
            {
                bool exist = await _productService
                    .IfProductAvailableInStock(p.Id);

                if (exist) available.Add(p);
            }

            if (!available.Any())
            {
                // try sync recent changes (last 1 hour)
                await _sync.SyncChangedProductsAsync(
                    DateTime.UtcNow.AddHours(-1));

                candidates = await _ragService
                    .SemanticSearchAsync(q, topK: 10);

                foreach (var p in candidates)
                {
                    bool exist = await _productService
                    .IfProductAvailableInStock(p.Id);

                    if (exist) available.Add(p);
                }
            }

            var reply = await _ai
                .GenerateRecommendationAsync(intentDto, available, chatMessagesDto);
            
            await _userHistory.AddUserHistoryFromModelAsync(reply);

            return Success(reply, _loc[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<List<ChatMessageDto>>> Handle(
            GetUserChatMessageQuery request, CancellationToken cancellationToken)
        {
            var chatHistory = await _userHistory.GetChatMessage();

            return Success(chatHistory,
                _loc[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            DeleteUserMessageCommand request, CancellationToken cancellationToken)
        {
            await _userHistory.DeleteUserMessageAsunc(request.MsgId);

            return Deleted<string>(_loc[SharedResourceKeys
                .DataDeletedSuccessfully]);
        }

        private string BuildQueryFromIntent(IntentDto intent)
        {
            var sb = new List<string>();

            if (!string.IsNullOrWhiteSpace(intent.Category))
                sb.Add(intent.Category);

            if (intent.Features is { Count: > 0 })
                sb.Add(string.Join(" ", intent.Features));

            if (!string.IsNullOrWhiteSpace(intent.TargetPerson))
                sb.Add($"for {intent.TargetPerson}");

            if (intent.Budget.HasValue)
                sb.Add($"within budget {intent.Budget.Value} EGP");

            var query = string.Join(" ", sb);

            return string.Join(" ", query.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

    }
}
