using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.CreateCampaign
{
    public sealed class CreateCampaignCommandValidator : AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator()
        {
            RuleFor(x => x.TitleAr)
                .NotEmpty()
                .WithMessage("Arabic title is required.");

            RuleFor(x => x.TitleEn)
                .NotEmpty()
                .WithMessage("English title is required.");

            RuleFor(x => x.DescriptionAr)
                .NotEmpty()
                .WithMessage("Arabic description is required.");

            RuleFor(x => x.DescriptionEn)
                .NotEmpty()
                .WithMessage("English description is required.");

            RuleFor(x => x.GoalAmount)
                .GreaterThan(0)
                .WithMessage("Goal amount must be greater than zero.");

            RuleFor(x => x.GoalCurrency)
                .NotEmpty()
                 .WithMessage("Currency is required.")
                .Length(3)
                .WithMessage("Currency must contain exactly 3 characters.");

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required.");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required.");
        }
    }
}
