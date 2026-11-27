using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.RemoveCampaignBanner
{
    public sealed record RemoveCampaignBannerCommand(
        Guid CampaignId,
        byte[] RowVersion
    ) : IRequest<Result>;
}
