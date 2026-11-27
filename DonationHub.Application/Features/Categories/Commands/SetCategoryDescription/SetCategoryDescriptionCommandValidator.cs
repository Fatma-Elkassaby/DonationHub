using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.SetCategoryDescription
{
    public sealed class SetCategoryDescriptionCommandValidator : AbstractValidator<SetCategoryDescriptionCommand>
    {
        public SetCategoryDescriptionCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Category ID is required.");

            RuleFor(x => x.Language)
                .NotEmpty()
                .WithMessage("Language is required.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required.");
        }
    }
}
