using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.RefreshToken
{
    public sealed class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        public RefreshTokenCommandHandler(
            IIdentityService identityService,
            ITokenService tokenService,
            IRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _identityService = identityService;
            _tokenService = tokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand request,CancellationToken cancellationToken)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(request.RefreshToken)));
            var oldToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);
            if (oldToken is null)
            {
                return Result<RefreshTokenResponse>.Failure(
                    AuthErrors.RefreshTokenInvalid);
            }
            var now = _timeProvider.GetUtcNow();
            if (oldToken.IsExpired(now.UtcDateTime) ||
                oldToken.RevokedAt.HasValue ||
                oldToken.ReplacedByTokenId.HasValue)
            {
                return Result<RefreshTokenResponse>.Failure(AuthErrors.RefreshTokenInvalid);
            }
            var isActive = await _identityService.IsActiveAsync(oldToken.UserId);
            if (!isActive)
            {
                return Result<RefreshTokenResponse>.Failure(
                    AuthErrors.AccountDeactivated);
            }
            var profile = await _identityService.GetUserProfileAsync(oldToken.UserId);
            if (profile is null)
            {
                return Result<RefreshTokenResponse>.Failure(
                    AuthErrors.RefreshTokenInvalid);
            }
            var roles = await _identityService.GetRolesAsync(oldToken.UserId);
            var accessTokenResult = _tokenService.GenerateAccessToken(
                oldToken.UserId,
                profile.Value.Email,
                roles);
            var newRefreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64));
            var newRefreshTokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(newRefreshToken)));
            var refreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiry(now);
            var newTokenResult = Domain.RefreshTokens.RefreshToken.Create(
                newRefreshTokenHash,
                now.UtcDateTime,
                refreshTokenExpiresAt,
                oldToken.UserId);
            if (newTokenResult.IsFailure)
            {
                return Result<RefreshTokenResponse>.Failure(
                    newTokenResult.Error);
            }
            var newTokenEntity = newTokenResult.Value;
            oldToken.ReplaceWith(newTokenEntity, now.UtcDateTime);
             _refreshTokenRepository.Add(newTokenEntity);
            _refreshTokenRepository.Update(oldToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            var response = new RefreshTokenResponse
            {
                AccessToken = accessTokenResult.AccessToken,
                AccessTokenExpiresAtUtc = accessTokenResult.ExpiresAtUtc,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAtUtc = refreshTokenExpiresAt
            };
            return Result<RefreshTokenResponse>.Success(response);
        }
    }
}
