using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.Login
{
    public sealed class LoginCommandHandler
        : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public LoginCommandHandler(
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

        public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var userId = await _identityService.GetUserIdByEmailAsync(request.Email);
            if (userId is null)
                return Result<LoginResponse>.Failure(AuthErrors.InvalidCredentials);
            var isPasswordValid = await _identityService.CheckPasswordAsync(request.Email, request.Password);
            if (!isPasswordValid)
                return Result<LoginResponse>.Failure(AuthErrors.InvalidCredentials);
            var isActive = await _identityService.IsActiveAsync(userId.Value);
            if (!isActive)
                return Result<LoginResponse>.Failure(AuthErrors.AccountDeactivated);
            var roles = await _identityService.GetRolesAsync(userId.Value);
            var accessTokenResult = _tokenService.GenerateAccessToken(
                userId.Value,
                request.Email,
                roles);
            var refreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64));
            var refreshTokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
            var now = _timeProvider.GetUtcNow();
            var refreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiry(now);
            var refreshTokenResult = Domain.RefreshTokens.RefreshToken.Create(
                refreshTokenHash,
                now.UtcDateTime,
                refreshTokenExpiresAt,
                userId.Value);
            if (refreshTokenResult.IsFailure)
                return Result<LoginResponse>.Failure(refreshTokenResult.Error);
            _refreshTokenRepository.Add(refreshTokenResult.Value);
            var response = new LoginResponse
            {
                AccessToken = accessTokenResult.AccessToken,
                AccessTokenExpiresAtUtc = accessTokenResult.ExpiresAtUtc,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAtUtc = refreshTokenExpiresAt
            };
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result<LoginResponse>.Success(response);
        }
    }
}