using ClinicManagement.DTOs.Clinics;
using FluentValidation;

namespace ClinicManagement.Validators.Clinics
{
    public class UpdateClinicDtoValidator : AbstractValidator<UpdateClinicDto>
    {
        public UpdateClinicDtoValidator()
        {
            RuleFor(c => c.Name).NotEmpty().Length(3, 100);

            RuleFor(c => c.Specialty).NotEmpty().Length(3, 100);

            RuleFor(c => c.Phone).NotEmpty().Matches(@"^(010|011|012|015)\d{8}$");

            RuleFor(c => c.Location).NotEmpty();
        }
    }
}
