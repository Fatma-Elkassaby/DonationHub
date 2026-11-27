using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.RemoveCategoryDescription
{
    public sealed class RemoveCategoryDescriptionCommandValidator : AbstractValidator<RemoveCategoryDescriptionCommand>
    {
        public RemoveCategoryDescriptionCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Category ID is required.");

            RuleFor(x => x.Language)
                .NotEmpty()
                .WithMessage("Language is required.");
        }
    }
}
