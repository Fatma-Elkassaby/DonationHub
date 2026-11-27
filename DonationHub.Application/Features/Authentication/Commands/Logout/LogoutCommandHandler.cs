using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.Logout
{
    public sealed class LogoutCommandHandler
        : IRequestHandler<LogoutCommand, Result>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public LogoutCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }
        public async Task<Result> Handle(LogoutCommand request,CancellationToken cancellationToken)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(request.RefreshToken)));
            var refreshToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);
            if (refreshToken is null || refreshToken.UserId != request.UserId)
            {
                return Result.Failure(AuthErrors.RefreshTokenInvalid);
            }
            refreshToken.Revoke(_timeProvider.GetUtcNow().UtcDateTime);
            _refreshTokenRepository.Update(refreshToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Success();
        }
    }
}
