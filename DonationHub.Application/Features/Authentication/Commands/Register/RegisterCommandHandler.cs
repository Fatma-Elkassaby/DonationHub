using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Enums;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.Register
{
    public sealed class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
    {
        private readonly IIdentityService _identityService;

        public RegisterCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<RegisterResponse>> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            var preferredLanguage = request.PreferredLanguage.Trim().ToLowerInvariant();
            if (await _identityService.EmailExistsAsync(request.Email))
            {
                return Result<RegisterResponse>.Failure(
                    AuthErrors.EmailAlreadyExists);
            }
            var result = await _identityService.CreateUserAsync(
                request.Email,
                request.FullName,
                request.Password,
                preferredLanguage);
            if (result.UserId is null)
            {
                if (result.Errors.Contains("DuplicateEmail"))
                {
                    return Result<RegisterResponse>.Failure(
                        AuthErrors.EmailAlreadyExists);
                }
                return Result<RegisterResponse>.Failure(AuthErrors.UserCreationFailed);
            }
            var roleAdded = await _identityService.AddToRoleAsync(result.UserId.Value,UserRole.Donor);
            if (!roleAdded)
            {
                var userDeleted = await _identityService.DeleteUserAsync(
                    result.UserId.Value);

                if (!userDeleted)
                {
                    return Result<RegisterResponse>.Failure(
                        AuthErrors.RoleAssignmentAndCleanupFailed);
                }
                return Result<RegisterResponse>.Failure(
                    AuthErrors.RoleAssignmentFailed);
            }
            var response = new RegisterResponse
            {
                UserId = result.UserId.Value,
                Email = request.Email,
                FullName = request.FullName,
                PreferredLanguage = preferredLanguage
            };
            return Result<RegisterResponse>.Success(response);
        }
    }
}
