using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Errors
{
    public static class ValidationErrors
    {
        public static readonly Error Failed =
            new("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation);
    }
}
