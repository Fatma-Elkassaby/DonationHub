using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Category ID is required.");
            RuleFor(x => x.NameAr)
                .NotEmpty()
                .When(x => x.NameAr is not null)
                .WithMessage("Arabic name cannot be empty.")
                .MaximumLength(100)
                .WithMessage("Arabic name cannot exceed 100 characters.");

            RuleFor(x => x.NameEn)
                .NotEmpty()
                .When(x => x.NameEn is not null)
                .WithMessage("English name cannot be empty.")
                .MaximumLength(100)
                .WithMessage("English name cannot exceed 100 characters.");
            RuleFor(x => x)
                .Must(x => x.NameAr is not null || x.NameEn is not null)
                .WithMessage("At least one category name must be provided.");
        }
    }
}
