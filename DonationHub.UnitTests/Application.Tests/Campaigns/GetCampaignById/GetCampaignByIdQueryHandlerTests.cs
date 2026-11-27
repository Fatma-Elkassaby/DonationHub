using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.UnitTests.Abstractions;
using DonationHub.UnitTests.Factories;
using FluentAssertions;
using Moq;
namespace DonationHub.UnitTests.Application.Tests.Campaigns.GetCampaignById
{
    public class GetCampaignByIdQueryHandlerTests
    {
        private readonly ICampaignTestDataFactory _campaignFactory;
        public GetCampaignByIdQueryHandlerTests()
        {
            _campaignFactory = new CampaignTestDataFactory();
        }

        [Fact]
        public async Task Handle_WhenRaisedAmountExceedsGoal_ShouldCapProgressPercentAt100()
        {
            var campaignId = Guid.NewGuid();

            var campaignResponse = _campaignFactory.CreateCampaignResponse(
                id: campaignId,
                goalAmount: 10000,
                raisedAmount: 12000);

            var currentDate = new DateTimeOffset(
                _campaignFactory.CreatedAt);

            var handler = CreateHandler(campaignId, campaignResponse, currentDate);
            var query = new GetCampaignByIdQuery(campaignId, "ar");
            var result = await handler.Handle(query, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.ProgressPercent.Should().Be(100m);
        }

        [Fact]
        public async Task Handle_WhenEndDateIsInFuture_ShouldReturnCorrectDaysLeft()
        {
            var campaignId = Guid.NewGuid();
            var currentDate = new DateTimeOffset( _campaignFactory.CreatedAt);
            var campaignResponse = _campaignFactory.CreateCampaignResponse(
                id: campaignId,
                endDate: _campaignFactory.CreatedAt.AddDays(5));

            var handler = CreateHandler(campaignId, campaignResponse, currentDate);

            var query = new GetCampaignByIdQuery(campaignId, "ar");
            var result = await handler.Handle(query, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.DaysLeft.Should().Be(5);
        }

        [Fact]
        public async Task Handle_WhenEndDateIsInPast_ShouldReturnZeroDaysLeft()
        {
            var campaignId = Guid.NewGuid();

            var currentDate = new DateTimeOffset(
                _campaignFactory.CreatedAt);

            var campaignResponse = _campaignFactory.CreateCampaignResponse(
                id: campaignId,
                endDate: _campaignFactory.CreatedAt.AddDays(-2));

            var handler = CreateHandler(campaignId, campaignResponse, currentDate);

            var query = new GetCampaignByIdQuery(campaignId, "ar");
            var result = await handler.Handle(query, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.DaysLeft.Should().Be(0);
        }

        [Fact]
        public async Task Handle_WhenCampaignDoesNotExist_ShouldReturnNotFound()
        {
            var campaignId = Guid.NewGuid();

            var repositoryMock = new Mock<ICampaignRepository>();

            repositoryMock
                .Setup(repo => repo.GetByIdProjectedAsync(
                    campaignId,
                    "ar",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((GetCampaignByIdResponse?)null);

            var timeProviderMock = new Mock<TimeProvider>();

            var handler = new GetCampaignByIdQueryHandler(
                repositoryMock.Object,
                timeProviderMock.Object);

            var query = new GetCampaignByIdQuery(campaignId, "ar");
            var result = await handler.Handle(query, CancellationToken.None);
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignApplicationErrors.NotFound);
        }

        private static GetCampaignByIdQueryHandler CreateHandler(
            Guid campaignId,GetCampaignByIdResponse campaignResponse,DateTimeOffset currentDate)
        {
            var repositoryMock = new Mock<ICampaignRepository>();

            repositoryMock
                .Setup(repo => repo.GetByIdProjectedAsync(
                    campaignId,
                    "ar",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(campaignResponse);

            var timeProviderMock = new Mock<TimeProvider>();

            timeProviderMock
                .Setup(provider => provider.GetUtcNow())
                .Returns(currentDate);

            return new GetCampaignByIdQueryHandler(
                repositoryMock.Object,
                timeProviderMock.Object);
        }
    }
}
