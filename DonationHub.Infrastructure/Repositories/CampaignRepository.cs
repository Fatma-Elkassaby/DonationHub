using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Queries.GetCompletedCampaigns;
using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Campaigns.Enums;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Repositories
{
    public class CampaignRepository : GenericRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(DonationHubDbContext context)
            : base(context)
        {
        }

        public void SetOriginalRowVersion(Campaign campaign,byte[] rowVersion)
        {
            _context.Entry(campaign).Property(c => c.RowVersion).OriginalValue = rowVersion;
        }

        public async Task<GetCampaignByIdResponse?> GetByIdProjectedAsync(Guid id,string language,CancellationToken cancellationToken = default)
        {
            return await _context.Campaigns
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new GetCampaignByIdResponse(
                    c.Id,
                    language == "ar" ? c.TitleAr : c.TitleEn,
                    language == "ar" ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount.Amount,
                    c.RaisedAmount.Currency,
                    c.EndDate,
                    c.CategoryId,
                    c.BannerFileName,
                    c.Status.ToString(),
                    c.CreatedByUserId,
                    c.CreatedAt,
                    c.UpdatedAt,
                    c.RowVersion,
                    0m,
                    0
                ))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<GetAllCampaignsResponse>> GetAllActiveProjectedAsync(string language,CancellationToken cancellationToken = default)
        {
            return await _context.Campaigns
                .AsNoTracking()
                .Where(c => c.Status == CampaignStatus.Active)
                .Select(c => new GetAllCampaignsResponse(
                    c.Id,
                    language == "ar" ? c.TitleAr : c.TitleEn,
                    language == "ar" ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount.Amount,
                    c.RaisedAmount.Currency,
                    c.EndDate,
                    c.BannerFileName,
                    c.Status.ToString()))
                .ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<GetCompletedCampaignsResponse>> GetAllCompletedProjectedAsync(string language,CancellationToken cancellationToken = default)
        {
            return await _context.Campaigns
                .AsNoTracking()
                .Where(c => c.Status == CampaignStatus.Completed)
                .Select(c => new GetCompletedCampaignsResponse(
                    c.Id,
                    language == "ar" ? c.TitleAr : c.TitleEn,
                    language == "ar" ? c.DescriptionAr : c.DescriptionEn,
                    c.GoalAmount.Amount,
                    c.GoalAmount.Currency,
                    c.RaisedAmount.Amount,
                    c.RaisedAmount.Currency,
                    c.EndDate,
                    c.BannerFileName,
                    c.Status.ToString()))
                .ToListAsync(cancellationToken);
        }
        public async Task<Campaign?> GetByIdForUpdateAsync( Guid id,CancellationToken cancellationToken = default)
        {
            return await _context.Campaigns
                .FirstOrDefaultAsync(
                    c => c.Id == id,
                    cancellationToken);
        }
    }
}
