using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Contacts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Contacts.Commands.Handlers
{
    public class ContactCommandHandler : ResponseHandler,
        IRequestHandler<SendContactMessageCommand, Response<string>>
    {
        private readonly IContactService _contactService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        public ContactCommandHandler(
            IContactService contactService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _contactService = contactService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(SendContactMessageCommand request, CancellationToken cancellationToken)
        {
            var result = _contactService.SendContactMessage(request);

            if (result)
                return Success(string.Empty, _stringLocalizer[SharedResourceKeys.ContactSuccess]);

            return Fail<string>(_stringLocalizer[SharedResourceKeys.ContactFailed]);
        }
    }
}
