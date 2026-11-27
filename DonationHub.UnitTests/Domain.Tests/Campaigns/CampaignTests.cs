using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Campaigns.Enums;
using DonationHub.Domain.Campaigns.Errors;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.Donations;
using FluentAssertions;
using DonationHub.UnitTests.Abstractions;
using DonationHub.UnitTests.Factories;

namespace DonationHub.UnitTests.Domain.Tests.Campaigns
{
    public class CampaignTests
    {
        private readonly ICampaignTestDataFactory _campaignFactory;
        private readonly IDonationTestDataFactory _donationFactory;
        public CampaignTests()
        {
            _campaignFactory = new CampaignTestDataFactory();
            _donationFactory = new DonationTestDataFactory();
        }

        [Fact]
        public void Create_WhenGoalAmountIsZero_ShouldReturnGoalAmountInvalidError()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var goalAmountResult = Money.Create(0, "EGP");
            goalAmountResult.IsSuccess.Should().BeTrue();

            var result = Campaign.Create(
                "حملة علاج",
                "Treatment Campaign",
                "وصف الحملة",
                "Campaign description",
                goalAmountResult.Value,
                createdAt.AddDays(10),
                Guid.NewGuid(),
                null,
                Guid.NewGuid(),
                createdAt);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignErrors.GoalAmountInvalid);
        }

        [Fact]
        public void Create_WhenEndDateIsInThePast_ShouldReturnEndDateInPastError()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var goalAmountResult = Money.Create(1000, "EGP");
            goalAmountResult.IsSuccess.Should().BeTrue();

            var endDate = createdAt.AddDays(-1);

            var result = Campaign.Create(
                "حملة علاج",
                "Treatment Campaign",
                "وصف الحملة",
                "Campaign description",
                goalAmountResult.Value,
                endDate,
                Guid.NewGuid(),
                null,
                Guid.NewGuid(),
                createdAt);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignErrors.EndDateInPast);
        }

        [Fact]
        public void ChangeGoalAmount_WhenNewGoalIsLessThanRaisedAmount_ShouldReturnGoalBelowRaisedError()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var campaignResult = _campaignFactory.CreateCampaign();
            campaignResult.IsSuccess.Should().BeTrue();

            var campaign = campaignResult.Value;

            var donationResult = _donationFactory.CreateDonation(
                campaign.Id,
                amount: 7000);

            donationResult.IsSuccess.Should().BeTrue();

            var donation = donationResult.Value;

            var donationStatusResult = donation.MarkAsSucceeded(
                createdAt.AddHours(1));

            donationStatusResult.IsSuccess.Should().BeTrue();

            var addDonationResult = campaign.AddSuccessfulDonation(
                donation,
                createdAt.AddHours(1));

            addDonationResult.IsSuccess.Should().BeTrue();

            var newGoalAmountResult = Money.Create(5000, "EGP");
            newGoalAmountResult.IsSuccess.Should().BeTrue();

            var result = campaign.ChangeGoalAmount(
                newGoalAmountResult.Value,
                createdAt.AddDays(1));

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignErrors.GoalBelowRaised);
        }

        [Fact]
        public void ChangeTitleAr_WhenCampaignIsCompleted_ShouldReturnNotActiveError()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var campaignResult = _campaignFactory.CreateCampaign();
            campaignResult.IsSuccess.Should().BeTrue();

            var campaign = campaignResult.Value;

            var donationResult = _donationFactory.CreateDonation(
                campaign.Id,
                amount: 10000);

            donationResult.IsSuccess.Should().BeTrue();

            var donation = donationResult.Value;

            var donationStatusResult = donation.MarkAsSucceeded(
                createdAt.AddHours(1));

            donationStatusResult.IsSuccess.Should().BeTrue();

            var addDonationResult = campaign.AddSuccessfulDonation(
                donation,
                createdAt.AddHours(1));

            addDonationResult.IsSuccess.Should().BeTrue();

            campaign.Status.Should().Be(CampaignStatus.Completed);

            var result = campaign.ChangeTitleAr(
                "عنوان جديد",
                createdAt.AddDays(1));

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignErrors.NotActive);
        }

        [Fact]
        public void ChangeTitleAr_WhenCampaignIsExpired_ShouldReturnNotActiveError()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var campaignResult = _campaignFactory.CreateCampaign();
            campaignResult.IsSuccess.Should().BeTrue();

            var campaign = campaignResult.Value;

            var expireAt = createdAt.AddDays(11);

            var expireResult = campaign.MarkAsExpired(expireAt);
            expireResult.IsSuccess.Should().BeTrue();

            var result = campaign.ChangeTitleAr(
                "عنوان جديد",
                expireAt.AddHours(1));

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignErrors.NotActive);
        }

        [Fact]
        public void AddSuccessfulDonation_WhenGoalIsReached_ShouldMarkCampaignAsCompleted()
        {
            var createdAt = _campaignFactory.CreatedAt;

            var campaignResult = _campaignFactory.CreateCampaign();
            campaignResult.IsSuccess.Should().BeTrue();

            var campaign = campaignResult.Value;

            var firstDonationResult = _donationFactory.CreateDonation(
                campaign.Id,
                amount: 8000);

            firstDonationResult.IsSuccess.Should().BeTrue();

            var firstDonation = firstDonationResult.Value;

            var firstStatusResult = firstDonation.MarkAsSucceeded(createdAt);
            firstStatusResult.IsSuccess.Should().BeTrue();

            var secondDonationResult = _donationFactory.CreateDonation(
                campaign.Id,
                amount: 2000);

            secondDonationResult.IsSuccess.Should().BeTrue();

            var secondDonation = secondDonationResult.Value;

            var secondStatusResult = secondDonation.MarkAsSucceeded(createdAt);
            secondStatusResult.IsSuccess.Should().BeTrue();

            var firstResult = campaign.AddSuccessfulDonation(
                firstDonation,
                createdAt);

            var secondResult = campaign.AddSuccessfulDonation(
                secondDonation,
                createdAt);

            firstResult.IsSuccess.Should().BeTrue();
            secondResult.IsSuccess.Should().BeTrue();

            campaign.RaisedAmount.Amount.Should().Be(10000);
            campaign.Status.Should().Be(CampaignStatus.Completed);
        }
    }
}
