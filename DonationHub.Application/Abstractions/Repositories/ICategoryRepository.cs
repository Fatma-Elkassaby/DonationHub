using DonationHub.Application.Features.Categories.Queries.GetAllCategories;
using DonationHub.Application.Features.Categories.Queries.GetCategoryById;
using DonationHub.Domain.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Abstractions.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<bool> ExistsByNameArAsync(string nameAr,Guid? excludeCategoryId = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameEnAsync(string nameEn,Guid? excludeCategoryId = null,
            CancellationToken cancellationToken = default);

        Task<bool> HasCampaignsAsync(Guid categoryId,CancellationToken cancellationToken = default);

        Task<GetCategoryByIdResponse?> GetProjectedByIdAsync(Guid id,CancellationToken cancellationToken = default);
        
        Task<IReadOnlyList<GetAllCategoriesResponse>> GetAllProjectedAsync(CancellationToken cancellationToken = default);
    }
}
