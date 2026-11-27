using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Exceptions;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.SetCampaignBanner
{
    public sealed class SetCampaignBannerCommandHandler
        : IRequestHandler<SetCampaignBannerCommand, Result>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public SetCampaignBannerCommandHandler(
            ICampaignRepository campaignRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            SetCampaignBannerCommand request,
            CancellationToken cancellationToken)
        {
            var campaign = await _campaignRepository.GetByIdForUpdateAsync(request.CampaignId,cancellationToken);
            if (campaign is null)
                return Result.Failure(CampaignApplicationErrors.NotFound);
            _campaignRepository.SetOriginalRowVersion(campaign,request.RowVersion);
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var result = campaign.SetBannerFileName(request.BannerFileName,now);
            if (result.IsFailure)
                return Result.Failure(result.Error);
            try
            {
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (ConcurrencyConflictException)
            {
                return Result.Failure(
                    CampaignApplicationErrors.ConcurrencyConflict);
            }
            return Result.Success();
        }
    }
}
