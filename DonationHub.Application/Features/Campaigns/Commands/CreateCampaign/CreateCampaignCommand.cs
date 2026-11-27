using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.CreateCampaign
{
    public sealed record CreateCampaignCommand(
        string TitleAr,
        string TitleEn,
        string DescriptionAr,
        string DescriptionEn,
        decimal GoalAmount,
        string GoalCurrency,
        DateTime EndDate,
        Guid CategoryId,
        string? BannerFileName,
        Guid CreatedByUserId
    ) : IRequest<Result<Guid>>;
}
