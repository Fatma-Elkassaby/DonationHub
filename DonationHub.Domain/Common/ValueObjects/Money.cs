using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects.Errors;

namespace DonationHub.Domain.Common.ValueObjects
{
    public class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; }

        private Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }
        public static Result<Money> Create(decimal amount, string currency)
        {
            if (amount < 0)
                return Result<Money>.Failure(
                    MoneyErrors.AmountCannotBeNegative);
            if (string.IsNullOrWhiteSpace(currency))
                return Result<Money>.Failure(
                    MoneyErrors.CurrencyRequired);
            currency = currency.Trim().ToUpperInvariant();
            if (currency.Length != 3 || !currency.All(char.IsLetter))
                return Result<Money>.Failure(
                    MoneyErrors.InvalidCurrency);
            var money = new Money(amount, currency);
            return Result<Money>.Success(money);
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}
