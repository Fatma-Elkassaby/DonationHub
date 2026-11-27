using DonationHub.Domain.Common.Results;
using DonationHub.Domain.IdempotencyRecords.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.IdempotencyRecords
{
    public class IdempotencyRecord
    {
        public string Key { get; private set; } = string.Empty;
        public Guid UserId { get; private set; }
        public string RequestHash { get; private set; } = string.Empty;
        public int ResponseStatusCode { get; private set; }
        public string ResponseBody { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        private IdempotencyRecord() { }
        private IdempotencyRecord(string key,Guid userId,string requestHash,int responseStatusCode,string responseBody,DateTime createdAt,DateTime expiresAt)
        {
            Key = key;
            UserId = userId;
            RequestHash = requestHash;
            ResponseStatusCode = responseStatusCode;
            ResponseBody = responseBody;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
        }
        public static Result<IdempotencyRecord> Create(string key,Guid userId,string requestHash,int responseStatusCode,string responseBody,DateTime createdAt,DateTime expiresAt)
        {
            if (string.IsNullOrWhiteSpace(key))
                return Result<IdempotencyRecord>.Failure(
                    IdempotencyRecordErrors.KeyRequired);
            if (userId == Guid.Empty)
                return Result<IdempotencyRecord>.Failure(
                    IdempotencyRecordErrors.UserIdRequired);
            if (string.IsNullOrWhiteSpace(requestHash))
                return Result<IdempotencyRecord>.Failure(
                    IdempotencyRecordErrors.RequestHashRequired);
            if (expiresAt <= createdAt)
                return Result<IdempotencyRecord>.Failure(
                    IdempotencyRecordErrors.ExpirationDateInvalid);
            var record = new IdempotencyRecord(
                key.Trim(),
                userId,
                requestHash.Trim(),
                responseStatusCode,
                responseBody,
                createdAt,
                expiresAt);
            return Result<IdempotencyRecord>.Success(record);
        }
    }
}
