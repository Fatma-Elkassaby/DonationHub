using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Categories;
using DonationHub.Domain.Campaigns;
using FluentAssertions;
using Moq;
namespace DonationHub.UnitTests.Application.Tests.Campaigns.CreateCampaign
{
    public sealed class CreateCampaignCommandHandlerTests
    {
        private readonly Mock<ICampaignRepository> _campaignRepositoryMock;
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<TimeProvider> _timeProviderMock;
        private readonly CreateCampaignCommandHandler _handler;
        private readonly DateTime _currentDate =new(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc);

        public CreateCampaignCommandHandlerTests()
        {
            _campaignRepositoryMock = new Mock<ICampaignRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _timeProviderMock = new Mock<TimeProvider>();
            _timeProviderMock
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(_currentDate));

            _handler = new CreateCampaignCommandHandler(
                _campaignRepositoryMock.Object,
                _categoryRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _timeProviderMock.Object);
        }

        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ShouldReturnNotFoundWithoutSaving()
        {
            var command = CreateValidCommand();

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAsync(
                    command.CategoryId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CategoryApplicationErrors.NotFound);

            _campaignRepositoryMock.Verify(
                x => x.Add(It.IsAny<Campaign>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Handle_WhenCategoryExists_ShouldAddCampaignAndSaveOnce()
        {
            var command = CreateValidCommand();
            var categoryResult = Category.Create(
                "طبي",
                "Medical",
                null,
                null,
                _currentDate);

            categoryResult.IsSuccess.Should().BeTrue();

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAsync(
                    command.CategoryId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(categoryResult.Value);

            _unitOfWorkMock
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeEmpty();

            _campaignRepositoryMock.Verify(
                x => x.Add(It.Is<Campaign>(
                    campaign => campaign.CategoryId == command.CategoryId)),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        private CreateCampaignCommand CreateValidCommand()
        {
            return new CreateCampaignCommand(
                TitleAr: "حملة تبرع",
                TitleEn: "Donation Campaign",
                DescriptionAr: "وصف الحملة",
                DescriptionEn: "Campaign Description",
                GoalAmount: 10000,
                GoalCurrency: "EGP",
                EndDate: _currentDate.AddDays(10),
                CategoryId: Guid.NewGuid(),
                BannerFileName: null,
                CreatedByUserId: Guid.NewGuid());
        }
    }
}
