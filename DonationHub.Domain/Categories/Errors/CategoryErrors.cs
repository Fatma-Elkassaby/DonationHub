using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.Categories.Errors
{
    public static class CategoryErrors
    {
        public static readonly Error NameArRequired =
            new("Category.NameArRequired", "Arabic category name is required.", ErrorType.Validation);

        public static readonly Error NameArTooLong =
            new("Category.NameArTooLong", "Arabic category name cannot exceed 100 characters.", ErrorType.Validation);

        public static readonly Error NameEnRequired =
            new("Category.NameEnRequired", "English category name is required.", ErrorType.Validation);

        public static readonly Error NameEnTooLong =
            new("Category.NameEnTooLong", "English category name cannot exceed 100 characters.", ErrorType.Validation);

        public static readonly Error DescriptionArRequired =
            new("Category.DescriptionArRequired", "Arabic category description cannot be empty.", ErrorType.Validation);

        public static readonly Error DescriptionEnRequired =
            new("Category.DescriptionEnRequired", "English category description cannot be empty.", ErrorType.Validation);

        public static readonly Error HasCampaigns =
            new("Category.HasCampaigns", "Cannot delete a category with associated campaigns.", ErrorType.Conflict);
    }
}
