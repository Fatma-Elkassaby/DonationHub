using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed record GetCampaignByIdQuery(Guid Id, string Language)
        : IRequest<Result<GetCampaignByIdResponse>>;
}
