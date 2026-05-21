using FluentValidation;
using HotelManagementSystemAPI.Models;

namespace HotelManagementSystemAPI.Validators
{
    public class StaffValidator : AbstractValidator<Staff>
    {
        public StaffValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required.")
                .MaximumLength(100).WithMessage("Full Name cannot exceed 100 characters.");

            RuleFor(x => x.Role)
                .MaximumLength(50).WithMessage("Role cannot exceed 50 characters.");

            RuleFor(x => x.ContactNumber)
                .MaximumLength(20).WithMessage("Contact Number cannot exceed 20 digits.");

            RuleFor(x => x.Email)
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.")
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Email format is invalid.");

            RuleFor(x => x.JoiningDate)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
                .When(x => x.JoiningDate.HasValue)
                .WithMessage("Joining date cannot be in the future.");
        }
    }
}
