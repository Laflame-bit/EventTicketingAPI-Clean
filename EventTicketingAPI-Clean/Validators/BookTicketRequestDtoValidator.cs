using EventTicketingAPI_Clean.DTOs.Request;
using FluentValidation;

namespace EventTicketingAPI_Clean.Validators;

public class BookTicketRequestDtoValidator : AbstractValidator<BookTicketRequestDto>
{
    public BookTicketRequestDtoValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.EventId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be at least 1.");
    }
}