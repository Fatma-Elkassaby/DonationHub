using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.SetCampaignBanner
{
    public sealed class SetCampaignBannerCommandValidator : AbstractValidator<SetCampaignBannerCommand>
    {
        public SetCampaignBannerCommandValidator()
        {
            RuleFor(x => x.CampaignId)
                .NotEmpty()
                .WithMessage("Campaign ID is required.");

            RuleFor(x => x.BannerFileName)
                .NotEmpty()
                .WithMessage("Banner file name is required.");

            RuleFor(x => x.RowVersion)
                .NotEmpty()
                .WithMessage("Campaign RowVersion is required.");
        }
    }
}
