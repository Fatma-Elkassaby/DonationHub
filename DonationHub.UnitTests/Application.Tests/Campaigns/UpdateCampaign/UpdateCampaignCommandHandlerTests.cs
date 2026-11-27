using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Exceptions;
using DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Common.ValueObjects;
using FluentAssertions;
using Moq;

namespace DonationHub.UnitTests.Application.Tests.Campaigns.UpdateCampaign
{
    public sealed class UpdateCampaignCommandHandlerTests
    {
        private readonly Mock<ICampaignRepository> _campaignRepositoryMock;
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<TimeProvider> _timeProviderMock;
        private readonly UpdateCampaignCommandHandler _handler;
        private readonly DateTime _currentDate =new(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc);

        public UpdateCampaignCommandHandlerTests()
        {
            _campaignRepositoryMock = new Mock<ICampaignRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _timeProviderMock = new Mock<TimeProvider>();
            _timeProviderMock
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(_currentDate));

            _handler = new UpdateCampaignCommandHandler(
                _campaignRepositoryMock.Object,
                _categoryRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _timeProviderMock.Object);
        }

        [Fact]
        public async Task Handle_WhenCampaignDoesNotExist_ShouldReturnNotFound()
        {
            var campaignId = Guid.NewGuid();
            var command = CreateUpdateCommand(campaignId);

            _campaignRepositoryMock
                .Setup(x => x.GetByIdForUpdateAsync(
                    campaignId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Campaign?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignApplicationErrors.NotFound);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Handle_WhenConcurrencyConflictOccurs_ShouldReturnConcurrencyConflict()
        {
            var campaign = CreateValidCampaign();
            var command = CreateUpdateCommand(campaign.Id);

            _campaignRepositoryMock
                .Setup(x => x.GetByIdForUpdateAsync(
                    campaign.Id,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(campaign);

            _unitOfWorkMock
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ConcurrencyConflictException("Concurrency conflict."));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CampaignApplicationErrors.ConcurrencyConflict);

            _campaignRepositoryMock.Verify(
                x => x.SetOriginalRowVersion(campaign, command.RowVersion),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        private Campaign CreateValidCampaign()
        {
            var moneyResult = Money.Create(10000, "EGP");
            moneyResult.IsSuccess.Should().BeTrue();

            var campaignResult = Campaign.Create(
                titleAr: "حملة تبرع",
                titleEn: "Donation Campaign",
                descriptionAr: "وصف الحملة",
                descriptionEn: "Donation campaign description",
                goalAmount: moneyResult.Value,
                endDate: _currentDate.AddDays(10),
                categoryId: Guid.NewGuid(),
                bannerFileName: null,
                createdByUserId: Guid.NewGuid(),
                createdAt: _currentDate);

            campaignResult.IsSuccess.Should().BeTrue();

            return campaignResult.Value;
        }

        private static UpdateCampaignCommand CreateUpdateCommand(Guid campaignId)
        {
            return new UpdateCampaignCommand(
                CampaignId: campaignId,
                TitleAr: null,
                TitleEn: "Updated Campaign",
                DescriptionAr: null,
                DescriptionEn: null,
                GoalAmount: null,
                GoalCurrency: null,
                EndDate: null,
                CategoryId: null,
                RowVersion: new byte[] { 1, 2, 3 });
        }
    }
}
