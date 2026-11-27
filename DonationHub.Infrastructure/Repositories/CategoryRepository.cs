using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Queries.GetAllCategories;
using DonationHub.Application.Features.Categories.Queries.GetCategoryById;
using DonationHub.Domain.Categories;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(DonationHubDbContext context) : base(context)
        {}
        public async Task<bool> ExistsByNameArAsync(string nameAr,Guid? excludeCategoryId = null,
            CancellationToken cancellationToken = default)
        {
            return await _context.Categories.AnyAsync(
                c => c.NameAr == nameAr &&(excludeCategoryId == null || c.Id != excludeCategoryId),
                cancellationToken);
        }

        public async Task<bool> ExistsByNameEnAsync(string nameEn,Guid? excludeCategoryId = null,
            CancellationToken cancellationToken = default)
        {
            return await _context.Categories.AnyAsync(
                c => c.NameEn == nameEn &&(excludeCategoryId == null || c.Id != excludeCategoryId),
                cancellationToken);
        }

        public async Task<bool> HasCampaignsAsync(Guid categoryId,CancellationToken cancellationToken = default)
        {
            return await _context.Campaigns.AnyAsync(campaign => campaign.CategoryId == categoryId,cancellationToken);
        }

        public async Task<GetCategoryByIdResponse?> GetProjectedByIdAsync(Guid id,CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new GetCategoryByIdResponse
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    DescriptionAr = c.DescriptionAr,
                    DescriptionEn = c.DescriptionEn
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<GetAllCategoriesResponse>> GetAllProjectedAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new GetAllCategoriesResponse
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    DescriptionAr = c.DescriptionAr,
                    DescriptionEn = c.DescriptionEn
                })
                .ToListAsync(cancellationToken);
        }
    }
}
