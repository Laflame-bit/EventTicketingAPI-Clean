using EventTicketingAPI_Clean.DTOs.Request;
using FluentValidation;

namespace EventTicketingAPI_Clean.Validators;

public class CancelTicketRequestDtoValidator : AbstractValidator<CancelTicketRequestDto>
{
    public CancelTicketRequestDtoValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}