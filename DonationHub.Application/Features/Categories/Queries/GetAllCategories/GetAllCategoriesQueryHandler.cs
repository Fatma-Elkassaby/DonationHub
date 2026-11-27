using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Queries.GetAllCategories
{
    public sealed class GetAllCategoriesQueryHandler
            : IRequestHandler<GetAllCategoriesQuery, Result<IReadOnlyList<GetAllCategoriesResponse>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<IReadOnlyList<GetAllCategoriesResponse>>> Handle(GetAllCategoriesQuery request,CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllProjectedAsync(cancellationToken);
            return Result<IReadOnlyList<GetAllCategoriesResponse>>.Success(categories);
        }
    }
}
