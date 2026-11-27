using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Donations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Abstractions
{
    public interface IDonationTestDataFactory
    {
        Result<Donation> CreateDonation(
            Guid campaignId,
            decimal amount = 1000);
    }
}
