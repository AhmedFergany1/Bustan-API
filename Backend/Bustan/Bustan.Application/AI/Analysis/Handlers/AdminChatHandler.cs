using Bustan.Application.AI.Analysis.IServices;
using Bustan.Application.AI.Analysis.Models;
using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.Common.Bases;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.AI.Analysis.Handlers
{
    public class AdminChatHandler : ResponseHandler,
        IRequestHandler<ProcessQuestionQuery, Response<string>>,
        IRequestHandler<GetAdminMessagesQuery, Response<List<ChatMessageDto>>>,
        IRequestHandler<DeleteAdminMessageCommand, Response<string>>
    {
        private readonly IAIService _aiService;
        private readonly ISqlExecutor _sqlExecutor;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly IAdminHistoryService _adminHistoryService;
        public AdminChatHandler(
            IAIService aiService,
            ISqlExecutor sqlExecutor,
            IStringLocalizer<SharedResources> localizer,
            IAdminHistoryService adminHistoryService)
        {
            _aiService = aiService;
            _sqlExecutor = sqlExecutor;
            _localizer = localizer;
            _adminHistoryService = adminHistoryService;
        }
        public async Task<Response<string>> Handle(
            ProcessQuestionQuery request, CancellationToken cancellationToken)
        {
            var sqlQuery = await _aiService.ConvertToSql(request.Question);

            if (sqlQuery.StartsWith("Error", StringComparison.OrdinalIgnoreCase))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Service_Error_Failure]);

            if (sqlQuery.StartsWith("Failed", StringComparison.OrdinalIgnoreCase))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Generation_Failed]);

            if (string.IsNullOrWhiteSpace(sqlQuery))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Response_Empty]);

            if (!sqlQuery.TrimStart()
                    .StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AISecurityViolation]);

            await _adminHistoryService.AddAdminHistoryAsync(request.Question);

            var result = await _sqlExecutor.Execute(sqlQuery);

            var finalAnswer = await _aiService
                .ExplainResult(request.Question, result);

            if (finalAnswer.StartsWith("Error", StringComparison.OrdinalIgnoreCase))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Service_Error_Failure]);

            if (finalAnswer.StartsWith("Failed", StringComparison.OrdinalIgnoreCase))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Generation_Failed]);

            if (string.IsNullOrWhiteSpace(finalAnswer))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.AI_Response_Empty]);

            var safeContent = finalAnswer.Length > 2000
                ? finalAnswer[..2000]
                : finalAnswer;

            await _adminHistoryService
                .AddAdminHistoryFromModelAsync(safeContent);

            return Success(finalAnswer, 
                _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<List<ChatMessageDto>>> Handle(GetAdminMessagesQuery request, CancellationToken cancellationToken)
        {
            var chatHistory = await _adminHistoryService.GetChatMessage();

            return Success(chatHistory,
                _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<string>> Handle(DeleteAdminMessageCommand request, CancellationToken cancellationToken)
        {
            await _adminHistoryService
                .DeleteAdminMessageAsunc(request.MsgId);

            return Deleted<string>(_localizer
                [SharedResourceKeys.DataDeletedSuccessfully]);
        }
    }
}
