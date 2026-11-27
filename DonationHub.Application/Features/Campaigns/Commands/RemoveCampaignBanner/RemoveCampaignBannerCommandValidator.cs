using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.RemoveCampaignBanner
{
    public sealed class RemoveCampaignBannerCommandValidator : AbstractValidator<RemoveCampaignBannerCommand>
    {
        public RemoveCampaignBannerCommandValidator()
        {
            RuleFor(x => x.CampaignId)
                .NotEmpty()
                .WithMessage("Campaign ID is required.");

            RuleFor(x => x.RowVersion)
                .NotEmpty()
                .WithMessage("Campaign RowVersion is required.");
        }
    }
}
