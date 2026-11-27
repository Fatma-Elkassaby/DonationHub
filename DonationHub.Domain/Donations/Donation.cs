using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.Donations.Enums;
using DonationHub.Domain.Donations.Errors;

namespace DonationHub.Domain.Donations
{
    public class Donation
    {
        public Guid Id { get; private set; } 
        public Guid CampaignId { get; private set; }
        public Guid DonorUserId { get; private set; }
        public Money Amount { get; private set; } = null!;
        public DonationStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public string? FailureReason { get; private set; }
        public DateTime? FailedAt { get; private set; }
        public string? ReceiptNumber { get; private set; }
        public string? ReceiptFileName { get; private set; }

        private Donation() { }
        private Donation(Guid id,Guid campaignId,Guid donorUserId,Money amount,DonationStatus status,DateTime createdAt)
        {
            Id = id;
            CampaignId = campaignId;
            DonorUserId = donorUserId;
            Amount = amount;
            Status = status;
            CreatedAt = createdAt;
        }
        public static Result<Donation> Create(Guid campaignId,Guid donorUserId,Money amount,DateTime createdAt)
        {
            if (campaignId == Guid.Empty)
                return Result<Donation>.Failure(DonationErrors.CampaignIdRequired);
            if (donorUserId == Guid.Empty)
                return Result<Donation>.Failure(DonationErrors.DonorUserIdRequired);
            if (amount is null)
                return Result<Donation>.Failure(DonationErrors.AmountRequired);
            if (amount.Amount <= 0)
                return Result<Donation>.Failure(DonationErrors.AmountOutOfRange);
            var donation = new Donation(
                Guid.NewGuid(),
                campaignId,
                donorUserId,
                amount,
                DonationStatus.Pending,
                createdAt);
            return Result<Donation>.Success(donation);
        }
        public Result MarkAsSucceeded(DateTime completedAt)
        {
            if (Status != DonationStatus.Pending)
                return Result.Failure(DonationErrors.InvalidState);
            Status = DonationStatus.Succeeded;
            CompletedAt = completedAt;
            return Result.Success();
        }
        public Result MarkAsFailed(string failureReason, DateTime failedAt)
        {
            if (Status != DonationStatus.Pending)
                return Result.Failure(DonationErrors.InvalidState);
            if (string.IsNullOrWhiteSpace(failureReason))
                return Result.Failure(DonationErrors.FailureReasonRequired);
            Status = DonationStatus.Failed;
            FailureReason = failureReason.Trim();
            FailedAt = failedAt;
            return Result.Success();
        }
        public Result SetReceipt(string receiptNumber, string receiptFileName)
        {
            if (Status != DonationStatus.Succeeded)
                return Result.Failure(DonationErrors.ReceiptRequiresSucceededDonation);
            if (ReceiptNumber is not null || ReceiptFileName is not null)
                return Result.Failure(DonationErrors.ReceiptAlreadyAssigned);
            if (string.IsNullOrWhiteSpace(receiptNumber))
                return Result.Failure(DonationErrors.ReceiptNumberRequired);
            if (string.IsNullOrWhiteSpace(receiptFileName))
                return Result.Failure(DonationErrors.ReceiptFileNameRequired);
            ReceiptNumber = receiptNumber.Trim();
            ReceiptFileName = receiptFileName.Trim();
            return Result.Success();
        }
    }
}