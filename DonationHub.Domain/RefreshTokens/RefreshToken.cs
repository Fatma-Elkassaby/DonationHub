using DonationHub.Domain.Common.Results;
using DonationHub.Domain.RefreshTokens.Errors;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;

namespace DonationHub.Domain.RefreshTokens
{
    public class RefreshToken
    {
        public Guid Id { get; private set; }
        public string TokenHash { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public Guid UserId { get; private set; }
        public Guid? ReplacedByTokenId { get; private set; }
        private RefreshToken() { }
        private RefreshToken(Guid id, string tokenHash, DateTime createdAt, DateTime expiresAt, Guid userId)
        {
            Id = id;
            TokenHash = tokenHash;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
            UserId = userId;
        }
        public static Result<RefreshToken> Create(string tokenHash, DateTime createdAt, DateTime expiresAt, Guid userId)
        {
            if (expiresAt <= createdAt)
                return Result<RefreshToken>.Failure(RefreshTokenErrors.ExpirationDateInvalid);
            if (string.IsNullOrWhiteSpace(tokenHash))
                return Result<RefreshToken>.Failure(RefreshTokenErrors.TokenHashRequired);
            if (userId == Guid.Empty)
                return Result<RefreshToken>.Failure(RefreshTokenErrors.UserIdRequired);
            var refreshToken = new RefreshToken(
                Guid.NewGuid(),
                tokenHash.Trim(),
                createdAt,
                expiresAt,
                userId);
            return Result<RefreshToken>.Success(refreshToken);
        }
        public bool IsExpired(DateTime time) 
        {
        return time >= ExpiresAt;
        }
        public Result Revoke(DateTime revokedAt)
        {
            if (RevokedAt.HasValue)
                return Result.Success();
            RevokedAt = revokedAt;
            return Result.Success();
        }
        public Result ReplaceWith(RefreshToken replacementToken, DateTime revokedAt)
        {
            if (replacementToken is null)
                return Result.Failure(RefreshTokenErrors.ReplacementTokenRequired);
            if (replacementToken.Id == Id)
                return Result.Failure(RefreshTokenErrors.CannotReplaceItself);
            if (replacementToken.UserId != UserId)
                return Result.Failure(RefreshTokenErrors.DifferentUser);
            if (RevokedAt.HasValue)
                return Result.Failure(RefreshTokenErrors.AlreadyRevoked);
            if (ReplacedByTokenId.HasValue)
                return Result.Failure(RefreshTokenErrors.AlreadyReplaced);
            ReplacedByTokenId = replacementToken.Id;
            return Revoke(revokedAt);
        }
    }
}
