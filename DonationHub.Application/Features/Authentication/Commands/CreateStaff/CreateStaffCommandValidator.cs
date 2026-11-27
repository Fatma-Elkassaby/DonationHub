using DonationHub.Domain.Common.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.CreateStaff
{
    public class CreateStaffCommandValidator : AbstractValidator<CreateStaffCommand>
    {
        public CreateStaffCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Email must be a valid email address.");

            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .MaximumLength(100)
                .WithMessage("Full name must not exceed 100 characters.");

            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage("Role is required.")
                .Must(role =>
                    Enum.TryParse<UserRole>(role, true, out var parsedRole) &&
                    Enum.IsDefined(typeof(UserRole), parsedRole) &&
                    (parsedRole == UserRole.Admin ||
                     parsedRole == UserRole.CampaignManager))
                .WithMessage("Role must be either Admin or CampaignManager.");
        }
    }
}
