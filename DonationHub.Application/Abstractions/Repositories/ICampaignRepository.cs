using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Queries.GetCompletedCampaigns;
using DonationHub.Domain.Campaigns;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Abstractions.Repositories
{
    public interface ICampaignRepository : IGenericRepository<Campaign>
    {
        void SetOriginalRowVersion(Campaign campaign,byte[] rowVersion);
        Task<IReadOnlyList<GetAllCampaignsResponse>>GetAllActiveProjectedAsync(string language,CancellationToken cancellationToken = default);
        Task<GetCampaignByIdResponse?> GetByIdProjectedAsync(Guid id,string language,CancellationToken cancellationToken = default);
        Task<IReadOnlyList<GetCompletedCampaignsResponse>> GetAllCompletedProjectedAsync(string language,CancellationToken cancellationToken = default);
        Task<Campaign?> GetByIdForUpdateAsync(Guid id,CancellationToken cancellationToken = default);
    }
}
