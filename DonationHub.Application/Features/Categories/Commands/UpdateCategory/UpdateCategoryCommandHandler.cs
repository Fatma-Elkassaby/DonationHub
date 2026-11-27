using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommandHandler
        : IRequestHandler<UpdateCategoryCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public UpdateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            UpdateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category is null)
                return Result.Failure(CategoryApplicationErrors.NotFound);
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            if (request.NameAr is not null)
            {
                var nameAr = request.NameAr.Trim();
                if (await _categoryRepository.ExistsByNameArAsync(nameAr, request.Id, cancellationToken))
                {
                    return Result.Failure(CategoryApplicationErrors.NameArAlreadyExists);
                }

                var result = category.ChangeNameAr(nameAr, now);
                if (result.IsFailure)
                    return result;
            }
            if (request.NameEn is not null)
            {
                var nameEn = request.NameEn.Trim();
                if (await _categoryRepository.ExistsByNameEnAsync(nameEn, request.Id, cancellationToken))
                {
                    return Result.Failure(CategoryApplicationErrors.NameEnAlreadyExists);
                }
                var result = category.ChangeNameEn(nameEn, now);
                if (result.IsFailure)
                    return result;
            }
            _categoryRepository.Update(category);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Success();
        }
    }
}
