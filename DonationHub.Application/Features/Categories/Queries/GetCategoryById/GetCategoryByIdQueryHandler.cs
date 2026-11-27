using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Queries.GetCategoryById
{
    public sealed class GetCategoryByIdQueryHandler
            : IRequestHandler<
                GetCategoryByIdQuery,
                Result<GetCategoryByIdResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdQueryHandler(
            ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<GetCategoryByIdResponse>> Handle(GetCategoryByIdQuery request,CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetProjectedByIdAsync(
                request.Id,
                cancellationToken);

            if (category is null)
            {
                return Result<GetCategoryByIdResponse>.Failure(
                    CategoryApplicationErrors.NotFound);
            }

            return Result<GetCategoryByIdResponse>.Success(category);
        }
    }
}
