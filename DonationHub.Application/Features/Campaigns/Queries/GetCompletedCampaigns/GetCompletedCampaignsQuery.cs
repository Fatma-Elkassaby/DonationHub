using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCompletedCampaigns
{
    public record GetCompletedCampaignsQuery(string Language)
        : IRequest<Result<IReadOnlyList<GetCompletedCampaignsResponse>>>;
}
