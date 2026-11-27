using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign
{
    public sealed record UpdateCampaignCommand(
        Guid CampaignId,
        string? TitleAr,
        string? TitleEn,
        string? DescriptionAr,
        string? DescriptionEn,
        decimal? GoalAmount,
        string? GoalCurrency,
        DateTime? EndDate,
         Guid? CategoryId,
        byte[] RowVersion
    ) : IRequest<Result>;
}
