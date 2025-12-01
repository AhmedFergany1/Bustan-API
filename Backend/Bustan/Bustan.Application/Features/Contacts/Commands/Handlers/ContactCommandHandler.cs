using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Contacts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.Contacts.Commands.Handlers
{
    public class ContactCommandHandler : ResponseHandler,
        IRequestHandler<SendContactMessageCommand, Response<string>>
    {
        private readonly IContactService _contactService;
        public ContactCommandHandler(IContactService contactService)
        {
            _contactService = contactService;
        }
        public async Task<Response<string>> Handle(SendContactMessageCommand request, CancellationToken cancellationToken)
        {
            var result = _contactService.SendContactMessage(request);

            if (result)
                return Success("contact us mail", "Message sent successfully");

            return Fail<string>("Failed to send message. Please try again later.");
        }
    }
}
