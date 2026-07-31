using EventTicketingAPI_Clean.DTOs.Request;
using FluentValidation;

namespace EventTicketingAPI_Clean.Validators;

public class TransferTicketRequestDtoValidator : AbstractValidator<TransferTicketRequestDto>
{
    public TransferTicketRequestDtoValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty();

        RuleFor(x => x.FromUserId)
            .NotEmpty();

        RuleFor(x => x.ToUserEmail)
            .NotEmpty()
            .EmailAddress();
    }
}