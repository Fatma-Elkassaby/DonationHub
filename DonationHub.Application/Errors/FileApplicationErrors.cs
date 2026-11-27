using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Errors
{
    public static class FileApplicationErrors
    {
        public static readonly Error InvalidType =
            new("File.InvalidType", "The uploaded file type is not allowed.", ErrorType.Validation);

        public static readonly Error TooLarge =
            new("File.TooLarge", "The uploaded file exceeds the maximum allowed size.", ErrorType.PayloadTooLarge);
    }
}
