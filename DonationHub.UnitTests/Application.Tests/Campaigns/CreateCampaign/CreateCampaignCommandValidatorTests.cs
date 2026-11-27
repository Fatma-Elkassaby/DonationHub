using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application.Tests.Campaigns.CreateCampaign
{
    public sealed class CreateCampaignCommandValidatorTests
    {
        private readonly CreateCampaignCommandValidator _validator;
        public CreateCampaignCommandValidatorTests()
        {
            _validator = new CreateCampaignCommandValidator();
        }

        [Fact]
        public void Validate_WhenArabicTitleIsMissing_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { TitleAr = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.TitleAr);
        }

        [Fact]
        public void Validate_WhenEnglishTitleIsMissing_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { TitleEn = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.TitleEn);
        }

        [Fact]
        public void Validate_WhenGoalAmountIsZero_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { GoalAmount = 0 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.GoalAmount);
        }

        [Fact]
        public void Validate_WhenCategoryIdIsEmpty_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { CategoryId = Guid.Empty };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        }

        [Fact]
        public void Validate_WhenArabicDescriptionIsMissing_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { DescriptionAr = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.DescriptionAr);
        }

        [Fact]
        public void Validate_WhenEnglishDescriptionIsMissing_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { DescriptionEn = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.DescriptionEn);
        }

        [Fact]
        public void Validate_WhenGoalCurrencyIsMissing_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { GoalCurrency = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.GoalCurrency);
        }

        [Fact]
        public void Validate_WhenGoalCurrencyLengthIsInvalid_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { GoalCurrency = "US" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.GoalCurrency);
        }

        [Fact]
        public void Validate_WhenEndDateIsDefault_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { EndDate = default };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.EndDate);
        }

        private static CreateCampaignCommand CreateValidCommand()
        {
            return new CreateCampaignCommand(
                TitleAr: "حملة تبرع",
                TitleEn: "Donation Campaign",
                DescriptionAr: "وصف الحملة",
                DescriptionEn: "Campaign Description",
                GoalAmount: 10000,
                GoalCurrency: "EGP",
                EndDate: new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                CategoryId: Guid.NewGuid(),
                BannerFileName: null,
                CreatedByUserId: Guid.NewGuid()
            );
        }
    }
}
