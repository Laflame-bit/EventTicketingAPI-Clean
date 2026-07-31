using EventTicketingAPI_Clean.DTOs.Request;
using FluentValidation;

namespace EventTicketingAPI_Clean.Validators;

public class RegisterUserRequestDtoValidator : AbstractValidator<RegisterUserRequestDto>
{
    public RegisterUserRequestDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?[0-9]{10,15}$")
            .WithMessage("Enter a valid phone number.");

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(role =>
                role == "Organizer" ||
                role == "Attendee")
            .WithMessage("Role must be Organizer or Attendee.");
    }
}