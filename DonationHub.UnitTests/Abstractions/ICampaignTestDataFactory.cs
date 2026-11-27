using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Common.Results;

namespace DonationHub.UnitTests.Abstractions
{
    public interface ICampaignTestDataFactory
    {
        DateTime CreatedAt { get; }

        GetCampaignByIdResponse CreateCampaignResponse(
            Guid? id = null,
            decimal goalAmount = 10000,
            decimal raisedAmount = 5000,
            DateTime? endDate = null);

        Result<Campaign> CreateCampaign(
            decimal goalAmount = 10000,
            DateTime? endDate = null);
    }
}
