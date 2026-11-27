using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.RemoveCategoryDescription
{
    public sealed class RemoveCategoryDescriptionCommandHandler
        : IRequestHandler<RemoveCategoryDescriptionCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public RemoveCategoryDescriptionCommandHandler(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(RemoveCategoryDescriptionCommand request,CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category is null)
                return Result.Failure(CategoryApplicationErrors.NotFound);
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            Result result;
            switch (request.Language.Trim().ToLowerInvariant())
            {
                case "ar":
                    result = category.RemoveDescriptionAr(now);
                    break;
                case "en":
                    result = category.RemoveDescriptionEn(now);
                    break;
                default:
                    return Result.Failure(CategoryApplicationErrors.InvalidLanguage);
            }
            if (result.IsFailure)
                return result;
            _categoryRepository.Update(category);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Success();
        }
    }
}
