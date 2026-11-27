using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;


namespace DonationHub.Domain.Common.ValueObjects.Errors
{
    public static class MoneyErrors
    {
        public static readonly Error AmountCannotBeNegative =
            new("Money.AmountCannotBeNegative", "Amount cannot be less than zero.",ErrorType.Validation);

        public static readonly Error CurrencyRequired =
            new("Money.CurrencyRequired","Currency is required.",ErrorType.Validation);

        public static readonly Error InvalidCurrency =
            new("Money.InvalidCurrency","Currency must be a 3-letter code.",ErrorType.Validation);
    }
}
