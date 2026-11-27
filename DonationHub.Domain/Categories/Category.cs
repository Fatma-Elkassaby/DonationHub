using DonationHub.Domain.Categories.Errors;
using DonationHub.Domain.Common.Results;


namespace DonationHub.Domain.Categories
{
    public class Category
    {
        public Guid Id { get; private set; }
        public string NameAr { get; private set; } = string.Empty;
        public string NameEn { get; private set; } = string.Empty;
        public string? DescriptionAr { get; private set; }
        public string? DescriptionEn { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private Category() { }
        private Category(
    Guid id,string nameAr,string nameEn,string? descriptionAr,string? descriptionEn,DateTime createdAt)
        {
            Id = id;
            NameAr = nameAr;
            NameEn = nameEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;
            CreatedAt = createdAt;
        }
        public static Result<Category> Create(string nameAr,string nameEn,string? descriptionAr,string? descriptionEn,DateTime createdAt)
        {
            var nameArResult = ValidateNameAr(nameAr);
            if (nameArResult.IsFailure)
                return Result<Category>.Failure(nameArResult.Error);
            var nameEnResult = ValidateNameEn(nameEn);
            if (nameEnResult.IsFailure)
                return Result<Category>.Failure(nameEnResult.Error);
            if (descriptionAr is not null)
            {
                descriptionAr = descriptionAr.Trim();

                if (descriptionAr.Length == 0)
                    descriptionAr = null;
            }
            if (descriptionEn is not null)
            {
                descriptionEn = descriptionEn.Trim();

                if (descriptionEn.Length == 0)
                    descriptionEn = null;
            }
            var category = new Category
            {
                Id = Guid.NewGuid(),
                NameAr = nameArResult.Value,
                NameEn = nameEnResult.Value,
                DescriptionAr = descriptionAr,
                DescriptionEn = descriptionEn,
                CreatedAt = createdAt
            };

            return Result<Category>.Success(category);
        }
        private static Result<string> ValidateNameAr(string? nameAr)
        {
            if (string.IsNullOrWhiteSpace(nameAr))
                return Result<string>.Failure(CategoryErrors.NameArRequired);
            nameAr = nameAr.Trim();
            if (nameAr.Length > 100)
                return Result<string>.Failure(CategoryErrors.NameArTooLong);
            return Result<string>.Success(nameAr);
        }
        private static Result<string> ValidateNameEn(string? nameEn)
        {
            if (string.IsNullOrWhiteSpace(nameEn))
                return Result<string>.Failure(CategoryErrors.NameEnRequired);
            nameEn = nameEn.Trim();
            if (nameEn.Length > 100)
                return Result<string>.Failure(CategoryErrors.NameEnTooLong);
            return Result<string>.Success(nameEn);
        }
        private static Result<string> ValidateDescriptionAr(string? descriptionAr)
        {
            if (string.IsNullOrWhiteSpace(descriptionAr))
                return Result<string>.Failure(CategoryErrors.DescriptionArRequired);
            return Result<string>.Success(descriptionAr.Trim());
        }

        private static Result<string> ValidateDescriptionEn(string? descriptionEn)
        {
            if (string.IsNullOrWhiteSpace(descriptionEn))
                return Result<string>.Failure(CategoryErrors.DescriptionEnRequired);
            return Result<string>.Success(descriptionEn.Trim());
        }
        public Result ChangeNameAr(string nameAr, DateTime updatedAt)
        {
            var result = ValidateNameAr(nameAr);
            if (result.IsFailure)
                return Result.Failure(result.Error);
            if (NameAr == result.Value)
                return Result.Success();
            NameAr = result.Value;
            UpdatedAt = updatedAt;
            return Result.Success();
        }

        public Result ChangeNameEn(string nameEn, DateTime updatedAt)
        {
            var result = ValidateNameEn(nameEn);
            if (result.IsFailure)
                return Result.Failure(result.Error);
            if (NameEn == result.Value)
                return Result.Success();
            NameEn = result.Value;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result SetDescriptionAr(string descriptionAr, DateTime updatedAt)
        {
            var result = ValidateDescriptionAr(descriptionAr);
            if (result.IsFailure)
                return Result.Failure(result.Error);
            if (DescriptionAr == result.Value)
                return Result.Success();
            DescriptionAr = result.Value;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result SetDescriptionEn(string descriptionEn, DateTime updatedAt)
        {
            var result = ValidateDescriptionEn(descriptionEn);
            if (result.IsFailure)
                return Result.Failure(result.Error);
            if (DescriptionEn == result.Value)
                return Result.Success();
            DescriptionEn = result.Value;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result RemoveDescriptionAr(DateTime updatedAt)
        {
            if (DescriptionAr is null)
                return Result.Success();
            DescriptionAr = null;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result RemoveDescriptionEn(DateTime updatedAt)
        {
            if (DescriptionEn is null)
                return Result.Success();
            DescriptionEn = null;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result EnsureCanBeDeleted(bool hasCampaigns)
        {
            if (hasCampaigns)
                return Result.Failure(CategoryErrors.HasCampaigns);
            return Result.Success();
        }
    }
}
