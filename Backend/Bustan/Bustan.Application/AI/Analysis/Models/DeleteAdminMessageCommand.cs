using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.AI.Analysis.Models
{
    public record DeleteAdminMessageCommand(string MsgId)
        : IRequest<Response<string>>
    {
    }
}
