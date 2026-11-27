using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Features.Donations.Errors
{
    public static class DonationApplicationErrors
    {
        public static readonly Error NotFound =
            new("Donation.NotFound", "Donation was not found.", ErrorType.NotFound);
    }
}
