using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign
{
    public sealed class UpdateCampaignCommandValidator : AbstractValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignCommandValidator()
        {
            RuleFor(x => x.CampaignId)
                .NotEmpty()
               .WithMessage("Campaign ID is required.");
            RuleFor(x => x.RowVersion)
                .NotEmpty()
                .WithMessage("Campaign RowVersion is required.");

            RuleFor(x => x)
                .Must(x =>
                    !string.IsNullOrWhiteSpace(x.TitleAr) ||
                    !string.IsNullOrWhiteSpace(x.TitleEn) ||
                    !string.IsNullOrWhiteSpace(x.DescriptionAr) ||
                    !string.IsNullOrWhiteSpace(x.DescriptionEn) ||
                    x.GoalAmount.HasValue ||
                    x.GoalCurrency is not null ||
                    x.EndDate.HasValue ||
                    x.CategoryId.HasValue)
                .WithMessage("At least one valid field must be provided for update.");


            RuleFor(x => x.CategoryId)
                .NotEqual(Guid.Empty)
                .When(x => x.CategoryId.HasValue)
                .WithMessage("Category ID cannot be empty.");

            RuleFor(x => x.GoalAmount)
                .GreaterThan(0)
                .When(x => x.GoalAmount.HasValue)
                .WithMessage("Goal amount must be greater than zero.");

            RuleFor(x => x.GoalCurrency)
                .NotEmpty()
                .When(x => x.GoalCurrency is not null)
                .WithMessage("Goal currency cannot be empty.");

            RuleFor(x => x)
                .Must(x => x.GoalAmount.HasValue == (x.GoalCurrency is not null))
                .WithMessage("Goal amount and currency must be provided together.");
        }
    }
}
