using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign
{
    public class DeleteCampaignCommandHandler
            : IRequestHandler<DeleteCampaignCommand, Result>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCampaignCommandHandler(ICampaignRepository campaignRepository,IUnitOfWork unitOfWork)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle( DeleteCampaignCommand request,CancellationToken cancellationToken)
        {
            var campaign = await _campaignRepository.GetByIdForUpdateAsync(request.Id,cancellationToken); if (campaign is null)
                return Result.Failure(CampaignApplicationErrors.NotFound);
            _campaignRepository.Delete(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Success();
        }
    }
}
