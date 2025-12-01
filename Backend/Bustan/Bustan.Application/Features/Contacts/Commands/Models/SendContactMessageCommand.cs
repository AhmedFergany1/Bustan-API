using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Contacts.Commands.Models
{
    public record SendContactMessageCommand : IRequest<Response<string>>
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Message { get; set; }
    }
}
