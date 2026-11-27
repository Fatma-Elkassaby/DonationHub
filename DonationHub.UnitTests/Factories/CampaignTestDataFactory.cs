using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.Donations;
using DonationHub.UnitTests.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Factories
{
    public class CampaignTestDataFactory : ICampaignTestDataFactory
    {
        private readonly DateTime _createdAt = new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc);
        public DateTime CreatedAt => _createdAt;
        public GetCampaignByIdResponse CreateCampaignResponse(
            Guid? id = null,
            decimal goalAmount = 10000,
            decimal raisedAmount = 5000,
            DateTime? endDate = null)
        {
            return new GetCampaignByIdResponse(
                id ?? Guid.NewGuid(),
                "حملة علاج",
                "Treatment Campaign",
                goalAmount,
                "EGP",
                raisedAmount,
                "EGP",
                endDate ?? _createdAt.AddDays(10),
                Guid.NewGuid(),
                null,
                "Active",
                Guid.NewGuid(),
                _createdAt,
                null,
                new byte[] { 1, 2, 3 },
                0,
                0);
        }
        public Result<Campaign> CreateCampaign(
            decimal goalAmount = 10000,
            DateTime? endDate = null)
        {
            var moneyResult = Money.Create(goalAmount, "EGP");

            if (moneyResult.IsFailure)
                return Result<Campaign>.Failure(moneyResult.Error);

            return Campaign.Create(
                titleAr: "حملة تجريبية",
                titleEn: "Test Campaign",
                descriptionAr: "وصف تجريبي",
                descriptionEn: "Test Description",
                goalAmount: moneyResult.Value,
                endDate: endDate ?? _createdAt.AddDays(10),
                categoryId: Guid.NewGuid(),
                bannerFileName: null,
                createdByUserId: Guid.NewGuid(),
                createdAt: _createdAt
            );
        }
    }
}
