using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Errors
{
    public static class IdempotencyApplicationErrors
    {
        public static readonly Error KeyReusedWithDifferentRequest =
            new("Idempotency.KeyReusedWithDifferentRequest", "The idempotency key was already used with a different request.", ErrorType.UnprocessableEntity);
    }
}
