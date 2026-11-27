using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Errors
{
    public static class CommonErrors
    {
        public static readonly Error RateLimited =
            new("Common.RateLimited", "Too many requests. Please try again later.", ErrorType.TooManyRequests);
    }
}
