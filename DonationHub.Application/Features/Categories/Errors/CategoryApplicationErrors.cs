using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Application.Features.Categories.Errors
{
    public static class CategoryApplicationErrors
    {
        public static readonly Error NotFound =
            new("Category.NotFound", "Category was not found.", ErrorType.NotFound);
        public static readonly Error NameArAlreadyExists =
            new("Category.NameArAlreadyExists","A category with the same Arabic name already exists.",ErrorType.Conflict);
        public static readonly Error NameEnAlreadyExists =
            new("Category.NameEnAlreadyExists","A category with the same English name already exists.",ErrorType.Conflict);
        public static readonly Error InvalidLanguage =
            new("Category.InvalidLanguage","Language must be either ar or en.",ErrorType.Validation);
    }
}
