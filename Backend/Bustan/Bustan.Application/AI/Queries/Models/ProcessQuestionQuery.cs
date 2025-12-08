using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.AI.Queries.Models
{
    public record ProcessQuestionQuery(string Question)
        : IRequest<Response<string>>
    {
    }
}
