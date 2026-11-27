using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.ProcessedStripeEvents.Errors
{
    public static class ProcessedStripeEventErrors
    {
        public static readonly Error EventIdRequired =
            new("ProcessedStripeEvent.EventIdRequired", "Stripe event ID is required.", ErrorType.Validation);
        public static readonly Error TypeRequired =
            new("ProcessedStripeEvent.TypeRequired", "Stripe event type is required.", ErrorType.Validation);
    }
}
