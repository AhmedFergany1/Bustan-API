using Bustan.Application.AI.Analysis.IServices;
using Bustan.Application.AI.Analysis.Models;
using Bustan.Application.Common.Bases;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.AI.Analysis.Handlers
{
    public class AIQueryHandler : ResponseHandler,
        IRequestHandler<ProcessQuestionQuery, Response<string>>
    {
        private readonly IAIService _aiService;
        private readonly ISqlExecutor _sqlExecutor;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public AIQueryHandler(
            IAIService aiService,
            ISqlExecutor sqlExecutor,
            IStringLocalizer<SharedResources> localizer)
        {
            _aiService = aiService;
            _sqlExecutor = sqlExecutor;
            _localizer = localizer;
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

            return Success(finalAnswer, 
                _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
