using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.RefreshTokens.Errors
{
    public static class RefreshTokenErrors
    {
        public static readonly Error ExpirationDateInvalid =
            new("RefreshToken.ExpirationDateInvalid", "Expiration date must be after creation date.", ErrorType.Validation);

        public static readonly Error TokenHashRequired =
            new("RefreshToken.TokenHashRequired", "Token hash is required.", ErrorType.Validation);

        public static readonly Error UserIdRequired =
            new("RefreshToken.UserIdRequired", "User ID cannot be empty.", ErrorType.Validation);

        public static readonly Error ReplacementTokenRequired =
            new("RefreshToken.ReplacementTokenRequired", "Replacement token is required.", ErrorType.Validation);

        public static readonly Error CannotReplaceItself =
            new("RefreshToken.CannotReplaceItself", "Refresh token cannot replace itself.", ErrorType.Conflict);

        public static readonly Error DifferentUser =
            new("RefreshToken.DifferentUser", "Replacement token must belong to the same user.", ErrorType.Conflict);

        public static readonly Error AlreadyRevoked =
            new("RefreshToken.AlreadyRevoked", "Revoked refresh token cannot be replaced.", ErrorType.Conflict);

        public static readonly Error AlreadyReplaced =
            new("RefreshToken.AlreadyReplaced", "Refresh token has already been replaced.", ErrorType.Conflict);
    }
}
