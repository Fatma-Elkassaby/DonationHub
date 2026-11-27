using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.Common.Errors
{
    public record Error(string Code,string Message,ErrorType Type)
    {
        public static readonly Error None = new Error(string.Empty, string.Empty, ErrorType.Failure);
    }
}
