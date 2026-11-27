using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Features.Authentication.Errors
{
    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials =
            new("Auth.InvalidCredentials", "Invalid email or password.", ErrorType.Unauthorized);

        public static readonly Error EmailAlreadyExists =
            new("Auth.EmailAlreadyExists", "An account with this email already exists.", ErrorType.Conflict);

        public static readonly Error RefreshTokenInvalid =
            new("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.", ErrorType.Unauthorized);

        public static readonly Error AccountDeactivated =
            new("Auth.AccountDeactivated", "The account is deactivated.", ErrorType.Forbidden);

        public static readonly Error StaffCreationFailed =
            new("Auth.StaffCreationFailed","Staff account creation failed.",ErrorType.Failure);

        public static readonly Error RoleAssignmentFailed =
            new("Auth.RoleAssignmentFailed", "Failed to assign the role to the user.", ErrorType.Failure);

        public static readonly Error RoleAssignmentAndCleanupFailed =
            new("Auth.RoleAssignmentAndCleanupFailed","Role assignment and user cleanup both failed.", ErrorType.Failure);

        public static readonly Error UserCreationFailed =
            new("Auth.UserCreationFailed","User account creation failed.",ErrorType.Failure);
        public static readonly Error UserNotFound =
            new("Auth.UserNotFound","The user was not found.",ErrorType.NotFound);
    }
}
