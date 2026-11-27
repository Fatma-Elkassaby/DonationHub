using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCompletedCampaigns
{
    public class GetCompletedCampaignsQueryHandler
        : IRequestHandler<
            GetCompletedCampaignsQuery,
            Result<IReadOnlyList<GetCompletedCampaignsResponse>>>
    {
        private readonly ICampaignRepository _campaignRepository;
        public GetCompletedCampaignsQueryHandler(
            ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }
        public async Task<Result<IReadOnlyList<GetCompletedCampaignsResponse>>> Handle(GetCompletedCampaignsQuery request,CancellationToken cancellationToken)
        {
            var campaigns = await _campaignRepository.GetAllCompletedProjectedAsync(request.Language,cancellationToken);
            return Result<IReadOnlyList<GetCompletedCampaignsResponse>>.Success(campaigns);
        }
    }
}
