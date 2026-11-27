using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.IdempotencyRecords.Errors
{
    public static class IdempotencyRecordErrors
    {
        public static readonly Error KeyRequired =
            new("IdempotencyRecord.KeyRequired","Idempotency key is required.",ErrorType.Validation);

        public static readonly Error UserIdRequired =
            new("IdempotencyRecord.UserIdRequired","User ID is required.",ErrorType.Validation);

        public static readonly Error RequestHashRequired =
            new("IdempotencyRecord.RequestHashRequired","Request hash is required.",ErrorType.Validation);

        public static readonly Error ExpirationDateInvalid =
            new("IdempotencyRecord.ExpirationDateInvalid","Expiration date must be after creation date.",ErrorType.Validation);
    }
}
