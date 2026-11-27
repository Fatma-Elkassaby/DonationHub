using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.ValueObjects;
using DonationHub.Domain.PaymentAttempts.Enums;
using DonationHub.Domain.PaymentAttempts.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.PaymentAttempts
{
    public class PaymentAttempt
    {
        public Guid Id { get; private set; }
        public Guid DonationId { get; private set; }
        public string StripeCheckoutSessionId { get; private set; } = string.Empty;
        public string? StripePaymentIntentId { get; private set; }
        public Money Amount { get; private set; } = null!;
        public PaymentAttemptStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public string? FailureCode { get; private set; }
        private PaymentAttempt() { }
        private PaymentAttempt(Guid id, Guid donationId, string stripeCheckoutSessionId, Money amount, PaymentAttemptStatus status, DateTime createdAt)
        {
            Id = id;
            DonationId = donationId;
            StripeCheckoutSessionId = stripeCheckoutSessionId;
            Amount = amount;
            Status = status;
            CreatedAt = createdAt;
        }
        public static Result<PaymentAttempt> Create(Guid donationId, string stripeCheckoutSessionId, Money amount, DateTime createdAt)
        {
            if (donationId == Guid.Empty)
                return Result<PaymentAttempt>.Failure(PaymentAttemptErrors.DonationIdRequired);
            if (string.IsNullOrWhiteSpace(stripeCheckoutSessionId))
                return Result<PaymentAttempt>.Failure(PaymentAttemptErrors.StripeCheckoutSessionIdRequired);
            if (amount is null)
                return Result<PaymentAttempt>.Failure(PaymentAttemptErrors.AmountRequired);
            if (amount.Amount <= 0)
                return Result<PaymentAttempt>.Failure(PaymentAttemptErrors.AmountOutOfRange);
            var paymentAttempt = new PaymentAttempt(
                Guid.NewGuid(),
                donationId,
                stripeCheckoutSessionId.Trim(),
                amount,
                PaymentAttemptStatus.Created,
                createdAt);
            return Result<PaymentAttempt>.Success(paymentAttempt);
        }
        public Result MarkAsSucceeded(string? stripePaymentIntentId, DateTime updatedAt)
        {
            if (Status != PaymentAttemptStatus.Created)
                return Result.Failure(PaymentAttemptErrors.InvalidState);
            Status = PaymentAttemptStatus.Succeeded;
            StripePaymentIntentId = stripePaymentIntentId;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result MarkAsFailed(string? failureCode, DateTime updatedAt)
        {
            if (Status != PaymentAttemptStatus.Created)
                return Result.Failure(PaymentAttemptErrors.InvalidState);
            Status = PaymentAttemptStatus.Failed;
            FailureCode = failureCode;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
        public Result MarkAsExpired(DateTime updatedAt)
        {
            if (Status != PaymentAttemptStatus.Created)
                return Result.Failure(PaymentAttemptErrors.InvalidState);
            Status = PaymentAttemptStatus.Expired;
            UpdatedAt = updatedAt;
            return Result.Success();
        }
    }
}
