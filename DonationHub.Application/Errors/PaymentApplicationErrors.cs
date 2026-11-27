using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Errors
{
    public static class PaymentApplicationErrors
    {
        public static readonly Error InvalidSignature =
            new("Payment.InvalidSignature", "Payment webhook signature is invalid.", ErrorType.Validation);
    }
}
