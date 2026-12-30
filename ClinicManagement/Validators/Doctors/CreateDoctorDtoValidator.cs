using ClinicManagement.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Validators.Doctors
{
    public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
    {
        public CreateDoctorDtoValidator()
        {
            RuleFor(d => d.FullName).NotEmpty().Length(3, 100);

            RuleFor(d => d.Email).EmailAddress().When(d => !string.IsNullOrWhiteSpace(d.Email));

            RuleFor(d => d.Phone).NotEmpty().Matches(@"^(010|011|012|015)\d{8}$")
                                 .WithMessage("Enter a valid Egyptian Phone number");

            RuleFor(d => d.Title).IsInEnum();

            RuleFor(d => d.YearsOfExperience).NotEmpty();

            RuleFor(d => d.ClinicId).NotEmpty();
        }
    }
}
