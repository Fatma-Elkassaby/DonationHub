using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;
namespace DonationHub.Application.Features.Campaigns.Errors
{
    public static class CampaignApplicationErrors
    {
        public static readonly Error NotFound =
            new("Campaign.NotFound", "Campaign was not found.", ErrorType.NotFound);

        public static readonly Error ConcurrencyConflict =
            new("Campaign.ConcurrencyConflict", "Campaign was modified by another request. Please try again.", ErrorType.Conflict);
    }
}
