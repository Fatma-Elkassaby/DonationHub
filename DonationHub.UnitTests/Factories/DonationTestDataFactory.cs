using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.Donations;
using DonationHub.UnitTests.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Factories
{
    public class DonationTestDataFactory : IDonationTestDataFactory
    {
        private readonly DateTime _createdAt = new(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc);
        public Result<Donation> CreateDonation(Guid campaignId, decimal amount = 1000)
        {
            var moneyResult = Money.Create(amount, "EGP");
            if (moneyResult.IsFailure)
                return Result<Donation>.Failure(moneyResult.Error);
            return Donation.Create(campaignId, Guid.NewGuid(), moneyResult.Value, _createdAt);
        }
    }
}
