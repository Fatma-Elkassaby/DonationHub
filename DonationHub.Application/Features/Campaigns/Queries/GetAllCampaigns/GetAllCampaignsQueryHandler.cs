using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns
{
    public sealed class GetAllCampaignsQueryHandler
        : IRequestHandler<
            GetAllCampaignsQuery,
            Result<IReadOnlyList<GetAllCampaignsResponse>>>
    {
        private readonly ICampaignRepository _campaignRepository;

        public GetAllCampaignsQueryHandler(
            ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }

        public async Task<Result<IReadOnlyList<GetAllCampaignsResponse>>> Handle(GetAllCampaignsQuery request,CancellationToken cancellationToken)
        {
            var campaigns = await _campaignRepository.GetAllActiveProjectedAsync(request.Language,cancellationToken);
            return Result<IReadOnlyList<GetAllCampaignsResponse>>.Success(campaigns);
        }
    }
}
