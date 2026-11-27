using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns
{
    public sealed record GetAllCampaignsQuery(string Language)
        : IRequest<Result<IReadOnlyList<GetAllCampaignsResponse>>>;
}
