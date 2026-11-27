using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.PaymentAttempts.Errors
{
    public static class PaymentAttemptErrors
    {
        public static readonly Error DonationIdRequired =
            new("PaymentAttempt.DonationIdRequired", "Donation ID is required.", ErrorType.Validation);
        public static readonly Error StripeCheckoutSessionIdRequired =
            new("PaymentAttempt.StripeCheckoutSessionIdRequired", "Stripe Checkout Session ID is required.", ErrorType.Validation);
        public static readonly Error AmountRequired =
            new("PaymentAttempt.AmountRequired", "Payment amount is required.", ErrorType.Validation);
        public static readonly Error AmountOutOfRange =
            new("PaymentAttempt.AmountOutOfRange", "Payment amount must be greater than zero.", ErrorType.UnprocessableEntity);
        public static readonly Error InvalidState =
            new("PaymentAttempt.InvalidState", "Payment attempt cannot perform this operation in its current state.", ErrorType.Conflict);
    }
}
