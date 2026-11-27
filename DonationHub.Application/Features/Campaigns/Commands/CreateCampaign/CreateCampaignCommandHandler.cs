using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Campaigns;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.CreateCampaign
{
    public sealed class CreateCampaignCommandHandler
        : IRequestHandler<CreateCampaignCommand, Result<Guid>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        public CreateCampaignCommandHandler(
            ICampaignRepository campaignRepository,
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result<Guid>> Handle(CreateCampaignCommand request,CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId,cancellationToken);
            if (category is null)
                return Result<Guid>.Failure(CategoryApplicationErrors.NotFound);
            var goalAmountResult = Money.Create(
                request.GoalAmount,
                request.GoalCurrency);
            if (goalAmountResult.IsFailure)
                return Result<Guid>.Failure(goalAmountResult.Error);
            var createdAt = _timeProvider.GetUtcNow().UtcDateTime;
            var campaignResult = Campaign.Create(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                goalAmountResult.Value,
                request.EndDate,
                request.CategoryId,
                request.BannerFileName,
                request.CreatedByUserId,
                createdAt);
            if (campaignResult.IsFailure)
                return Result<Guid>.Failure(campaignResult.Error);
            var campaign = campaignResult.Value;
            _campaignRepository.Add(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result<Guid>.Success(campaign.Id);
        }
    }
}
