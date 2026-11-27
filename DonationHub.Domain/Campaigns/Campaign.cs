using DonationHub.Domain.Campaigns.Enums;
using DonationHub.Domain.Campaigns.Errors;
using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.Donations;
using DonationHub.Domain.Donations.Enums;

namespace DonationHub.Domain.Campaigns
{
    public class Campaign : ISoftDeletable
    {
        public Guid Id { get; private set; }

        public string TitleAr { get; private set; } = string.Empty;
        public string TitleEn { get; private set; } = string.Empty;
        public string DescriptionAr { get; private set; } = string.Empty;
        public string DescriptionEn { get; private set; } = string.Empty;
        public Money GoalAmount { get; private set; } = null!;
        public Money RaisedAmount { get; private set; } = null!;
        public DateTime EndDate { get; private set; }
        public Guid CategoryId { get; private set; }
        public string? BannerFileName { get; private set; }
        public CampaignStatus Status { get; private set; }
        public Guid CreatedByUserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public byte[] RowVersion { get; private set; } = [];
        private Campaign() { }
        private Campaign(Guid id,string titleAr,string titleEn,string descriptionAr,string descriptionEn,
            Money goalAmount,Money raisedAmount,DateTime endDate,Guid categoryId,
            string? bannerFileName,CampaignStatus status,Guid createdByUserId,DateTime createdAt)
        {
            Id = id;
            TitleAr = titleAr;
            TitleEn = titleEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;
            GoalAmount = goalAmount;
            RaisedAmount = raisedAmount;
            EndDate = endDate;
            CategoryId = categoryId;
            BannerFileName = bannerFileName;
            Status = status;
            CreatedByUserId = createdByUserId;
            CreatedAt = createdAt;
        }
        public static Result<Campaign> Create(string titleAr,string titleEn,string descriptionAr,string descriptionEn,Money 
            goalAmount,DateTime endDate,Guid categoryId,string? bannerFileName,
            Guid createdByUserId,DateTime createdAt
            ) 
        {
            if (string.IsNullOrWhiteSpace(titleAr))
                return Result<Campaign>.Failure(CampaignErrors.TitleArRequired);
            if (string.IsNullOrWhiteSpace(titleEn))
                return Result<Campaign>.Failure(CampaignErrors.TitleEnRequired);
            if (string.IsNullOrWhiteSpace(descriptionAr))
                return Result<Campaign>.Failure(CampaignErrors.DescriptionArRequired);
            if (string.IsNullOrWhiteSpace(descriptionEn))
                return Result<Campaign>.Failure(CampaignErrors.DescriptionEnRequired);
            if (goalAmount is null)
                return Result<Campaign>.Failure(CampaignErrors.GoalAmountRequired);
            if (goalAmount.Amount <= 0)
                return Result<Campaign>.Failure(CampaignErrors.GoalAmountInvalid);
            if (endDate <= createdAt)
                return Result<Campaign>.Failure(CampaignErrors.EndDateInPast);
            if (categoryId == Guid.Empty)
                return Result<Campaign>.Failure(CampaignErrors.CategoryIdInvalid);
            if (createdByUserId == Guid.Empty)
                return Result<Campaign>.Failure(CampaignErrors.CreatedByUserIdInvalid);
            if (!string.IsNullOrWhiteSpace(bannerFileName))
                bannerFileName = bannerFileName.Trim();
            else
                bannerFileName = null;

            var raisedAmountResult = Money.Create(0, goalAmount.Currency);
            if (raisedAmountResult.IsFailure)
                return Result<Campaign>.Failure(raisedAmountResult.Error);
            var campaign = new Campaign(
                Guid.NewGuid(),
                titleAr.Trim(),
                titleEn.Trim(),
                descriptionAr.Trim(),
                descriptionEn.Trim(),
                goalAmount,
                raisedAmountResult.Value,
                endDate,
                categoryId,
                bannerFileName,
                CampaignStatus.Active,
                createdByUserId,
                createdAt);

            return Result<Campaign>.Success(campaign);
        }
        private Result EnsureCampaignIsActive()
        {
            if (Status != CampaignStatus.Active)
                return Result.Failure(CampaignErrors.NotActive);
            return Result.Success();
        }
        public Result SetBannerFileName(string bannerFileName, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (string.IsNullOrWhiteSpace(bannerFileName))
                return Result.Failure(CampaignErrors.BannerFileNameRequired);
            bannerFileName = bannerFileName.Trim();
            if (BannerFileName == bannerFileName)
                return Result.Success();
            BannerFileName = bannerFileName;
            UpdatedAt = updatedAt;
            return Result.Success();
        }

        public Result RemoveBannerFileName(DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (BannerFileName is null)
                return Result.Success();
            BannerFileName = null;
            UpdatedAt = updatedAt;
            return Result.Success();
        }

        public Result ChangeCategory(Guid categoryId, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (categoryId == Guid.Empty)
                return Result.Failure(CampaignErrors.CategoryIdInvalid);
            if (CategoryId == categoryId)
                return Result.Success();
            CategoryId = categoryId;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeTitleAr(string titleAr, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (string.IsNullOrWhiteSpace(titleAr))
                return Result.Failure(CampaignErrors.TitleArRequired);
            titleAr = titleAr.Trim();
            if (TitleAr == titleAr)
                return Result.Success();
            TitleAr = titleAr;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeTitleEn(string titleEn, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (string.IsNullOrWhiteSpace(titleEn))
                return Result.Failure(CampaignErrors.TitleEnRequired);
            titleEn = titleEn.Trim();
            if (TitleEn == titleEn)
                return Result.Success();
            TitleEn = titleEn;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeDescriptionAr(string descriptionAr, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (string.IsNullOrWhiteSpace(descriptionAr))
                return Result.Failure(CampaignErrors.DescriptionArRequired);
            descriptionAr = descriptionAr.Trim();
            if (DescriptionAr == descriptionAr)
                return Result.Success();
            DescriptionAr = descriptionAr;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeDescriptionEn(string descriptionEn, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (string.IsNullOrWhiteSpace(descriptionEn))
                return Result.Failure(CampaignErrors.DescriptionEnRequired);
            descriptionEn = descriptionEn.Trim();
            if (DescriptionEn == descriptionEn)
                return Result.Success();
            DescriptionEn = descriptionEn;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeEndDate(DateTime endDate, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (endDate <= updatedAt)
                return Result.Failure(CampaignErrors.EndDateInPast);
            if (EndDate == endDate)
                return Result.Success();
            EndDate = endDate;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result ChangeGoalAmount(Money goalAmount, DateTime updatedAt)
        {
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (goalAmount is null)
                return Result.Failure(CampaignErrors.GoalAmountRequired);
            if (goalAmount.Amount <= 0)
                return Result.Failure(CampaignErrors.GoalAmountInvalid);
            if (goalAmount.Currency != GoalAmount.Currency)
                return Result.Failure(CampaignErrors.GoalCurrencyMismatch);
            if (goalAmount.Amount < RaisedAmount.Amount)
                return Result.Failure(CampaignErrors.GoalBelowRaised);
            if (GoalAmount.Equals(goalAmount))
                return Result.Success();
            GoalAmount = goalAmount;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result MarkAsExpired(DateTime updatedAt)
        {
            if (Status == CampaignStatus.Expired)
                return Result.Success();
            if (Status == CampaignStatus.Completed)
                return Result.Failure(CampaignErrors.CannotExpireCompletedCampaign);
            if (EndDate > updatedAt)
                return Result.Failure(CampaignErrors.CannotExpireBeforeEndDate);
            Status = CampaignStatus.Expired;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        private void MarkAsCompleted(DateTime updatedAt
            )
        {
            Status = CampaignStatus.Completed;
            UpdatedAt = updatedAt;
        }
        public Result AddSuccessfulDonation(Donation donation, DateTime updatedAt)
        {
            if (donation is null)
                return Result.Failure(CampaignErrors.DonationRequired);
            if (donation.Status != DonationStatus.Succeeded)
                return Result.Failure(CampaignErrors.DonationNotSucceeded);
            if (donation.CampaignId != Id)
                return Result.Failure(CampaignErrors.DonationCampaignMismatch);
            if (donation.Amount.Currency != RaisedAmount.Currency)
                return Result.Failure(CampaignErrors.DonationCurrencyMismatch);
            var activeResult = EnsureCampaignIsActive();
            if (activeResult.IsFailure)
                return activeResult;
            if (EndDate <= updatedAt)
                return Result.Failure(CampaignErrors.AlreadyEnded);
            var newRaisedAmountResult = Money.Create(
                RaisedAmount.Amount + donation.Amount.Amount,
                RaisedAmount.Currency);
            if (newRaisedAmountResult.IsFailure)
                return Result.Failure(newRaisedAmountResult.Error);
            RaisedAmount = newRaisedAmountResult.Value;
            UpdatedAt = updatedAt;
            if (RaisedAmount.Amount >= GoalAmount.Amount)
                MarkAsCompleted(updatedAt);
            return Result.Success();
        }

        public void Delete(DateTime deletedAt)
        {
            IsDeleted = true;
            DeletedAt = deletedAt;
        }

        public void UndoDelete()
        {
            IsDeleted = false;
            DeletedAt = null;
        }
    }
}
