using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.SetCampaignBanner
{
    public sealed record SetCampaignBannerCommand(
        Guid CampaignId,
        string BannerFileName,
        byte[] RowVersion
    ) : IRequest<Result>;
}
