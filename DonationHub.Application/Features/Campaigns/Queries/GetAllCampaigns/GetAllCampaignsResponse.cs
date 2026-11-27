using DonationHub.Domain.Campaigns.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns
{
    public sealed record GetAllCampaignsResponse(
        Guid Id,
        string Title,
        string Description,
        decimal GoalAmount,
        string GoalCurrency,
        decimal RaisedAmount,
        string RaisedCurrency,
        DateTime EndDate,
        string? BannerFileName,
        string Status
    );
}
