using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Exceptions;
using DonationHub.Application.Features.Campaigns.Errors;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign
{
    public sealed class UpdateCampaignCommandHandler
            : IRequestHandler<UpdateCampaignCommand, Result>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public UpdateCampaignCommandHandler(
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

        public async Task<Result> Handle(UpdateCampaignCommand request,CancellationToken cancellationToken)
        {
            var campaign = await _campaignRepository.GetByIdForUpdateAsync(
                request.CampaignId,
                cancellationToken);
            if (campaign is null)
                return Result.Failure(CampaignApplicationErrors.NotFound);
            _campaignRepository.SetOriginalRowVersion(campaign,request.RowVersion);
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            if (!string.IsNullOrWhiteSpace(request.TitleAr))
            {
                var result = campaign.ChangeTitleAr(request.TitleAr, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (!string.IsNullOrWhiteSpace(request.TitleEn))
            {
                var result = campaign.ChangeTitleEn(request.TitleEn, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (!string.IsNullOrWhiteSpace(request.DescriptionAr))
            {
                var result = campaign.ChangeDescriptionAr(request.DescriptionAr, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (!string.IsNullOrWhiteSpace(request.DescriptionEn))
            {
                var result = campaign.ChangeDescriptionEn(request.DescriptionEn, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (request.GoalAmount.HasValue && request.GoalCurrency is not null)
            {
                var moneyResult = Money.Create(request.GoalAmount.Value,request.GoalCurrency);
                if (moneyResult.IsFailure)
                    return Result.Failure(moneyResult.Error);
                var result = campaign.ChangeGoalAmount(moneyResult.Value, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (request.EndDate.HasValue)
            {
                var result = campaign.ChangeEndDate(request.EndDate.Value, now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            if (request.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(
                    request.CategoryId.Value,
                    cancellationToken);
                if (category is null)
                    return Result.Failure(CategoryApplicationErrors.NotFound);
                var result = campaign.ChangeCategory(
                    request.CategoryId.Value,now);
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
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
