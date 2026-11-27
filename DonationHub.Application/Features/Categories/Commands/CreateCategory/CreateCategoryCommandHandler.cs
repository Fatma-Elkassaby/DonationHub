using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Categories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandHandler
            : IRequestHandler<CreateCategoryCommand, Result<Guid>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public CreateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }
        public async Task<Result<Guid>> Handle(CreateCategoryCommand request,CancellationToken cancellationToken)
        {
            if (await _categoryRepository.ExistsByNameArAsync(
                request.NameAr.Trim(),
                cancellationToken: cancellationToken))
            {
                return Result<Guid>.Failure(
                    CategoryApplicationErrors.NameArAlreadyExists);
            }
            if (await _categoryRepository.ExistsByNameEnAsync(
                request.NameEn.Trim(),
                cancellationToken: cancellationToken))
            {
                return Result<Guid>.Failure(
                    CategoryApplicationErrors.NameEnAlreadyExists);
            }
            var categoryResult = Category.Create(
                request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn,
                _timeProvider.GetUtcNow().UtcDateTime);
            if (categoryResult.IsFailure)
            {
                return Result<Guid>.Failure(categoryResult.Error);
            }
            var category = categoryResult.Value;
            _categoryRepository.Add(category);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result<Guid>.Success(category.Id);
        }
    }
}
