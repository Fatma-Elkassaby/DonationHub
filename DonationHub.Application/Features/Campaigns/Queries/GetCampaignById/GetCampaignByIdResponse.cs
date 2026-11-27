using DonationHub.Domain.Campaigns.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed record GetCampaignByIdResponse(
        Guid Id,
        string Title,
        string Description,
        decimal GoalAmount,
        string GoalCurrency,
        decimal RaisedAmount,
        string RaisedCurrency,
        DateTime EndDate,
        Guid CategoryId,
        string? BannerFileName,
        string Status,
        Guid CreatedByUserId,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        byte[] RowVersion,
        decimal ProgressPercent,
        int DaysLeft
    );
}
