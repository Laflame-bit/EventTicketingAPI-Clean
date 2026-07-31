using EventTicketingAPI_Clean.DTOs.Request;
using FluentValidation;

namespace EventTicketingAPI_Clean.Validators;

public class CreateEventRequestDtoValidator : AbstractValidator<CreateEventRequestDto>
{
    public CreateEventRequestDtoValidator()
    {
        RuleFor(x => x.OrganizerId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Date)
            .GreaterThan(DateTime.Now)
            .WithMessage("Event date must be in the future.");

        RuleFor(x => x.TotalCapacity)
            .GreaterThan(0);

        RuleFor(x => x.TicketPrice)
            .GreaterThanOrEqualTo(0);
    }
}