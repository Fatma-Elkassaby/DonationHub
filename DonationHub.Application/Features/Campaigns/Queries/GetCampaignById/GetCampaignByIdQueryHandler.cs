using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed class GetCampaignByIdQueryHandler
        : IRequestHandler<GetCampaignByIdQuery, Result<GetCampaignByIdResponse>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider _timeProvider;

        public GetCampaignByIdQueryHandler(
            ICampaignRepository campaignRepository,
            TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
        }

        public async Task<Result<GetCampaignByIdResponse>> Handle(GetCampaignByIdQuery request,CancellationToken cancellationToken)
        {
            var campaign = await _campaignRepository.GetByIdProjectedAsync(
                request.Id,
                request.Language,
                cancellationToken);
            if (campaign is null)
            {
                return Result<GetCampaignByIdResponse>.Failure(CampaignApplicationErrors.NotFound);
            }
            var progressPercent = Math.Min(100m,(campaign.RaisedAmount / campaign.GoalAmount) * 100m);
            var currentDate = _timeProvider.GetUtcNow().UtcDateTime;
            var remainingDays = (campaign.EndDate - currentDate).TotalDays;
            var daysLeft = Math.Max(0, (int)Math.Ceiling(remainingDays));
            var response = campaign with
            {
                ProgressPercent = progressPercent,
                DaysLeft = daysLeft
            };
            return Result<GetCampaignByIdResponse>.Success(response);
        }
    }
}