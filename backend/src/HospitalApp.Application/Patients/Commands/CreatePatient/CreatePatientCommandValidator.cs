using FluentValidation;

namespace HospitalApp.Application.Patients.Commands.CreatePatient;

public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
{
    public CreatePatientCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PrimaryPhone)
            .NotEmpty()
            .Matches(@"^\+[1-9]\d{1,14}$") // E.164 format
            .WithMessage("Phone number must be in E.164 format, e.g., +2348012345678");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.DateOfBirth).LessThan(DateTime.UtcNow);
        RuleFor(x => x.IdentityNumber).NotEmpty();
        RuleFor(x => x.ContactAddress).NotEmpty().MaximumLength(250);
    }
}
