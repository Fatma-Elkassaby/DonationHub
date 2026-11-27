using DonationHub.Domain.Categories;
using DonationHub.Domain.Categories.Errors;
using FluentAssertions;


namespace DonationHub.UnitTests.Domain.Tests
{
    public class CategoryTests
    {
        [Fact]
        public void EnsureCanBeDeleted_WhenCategoryHasCampaigns_ShouldReturnHasCampaignsError()
        {
            var categoryResult = Category.Create(
                nameAr: "طبي",
                nameEn: "Medical",
                descriptionAr: null,
                descriptionEn: null,
                createdAt: new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc));
            categoryResult.IsSuccess.Should().BeTrue();
            var category = categoryResult.Value;
            var hasCampaigns = true;
            var result = category.EnsureCanBeDeleted(hasCampaigns);
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(CategoryErrors.HasCampaigns);
        }
    }
}
