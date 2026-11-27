using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Queries.GetCurrentUser
{
    public sealed class GetCurrentUserQueryHandler
        : IRequestHandler<GetCurrentUserQuery, Result<GetCurrentUserResponse>>
    {
        private readonly IIdentityService _identityService;
        public GetCurrentUserQueryHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<Result<GetCurrentUserResponse>> Handle(GetCurrentUserQuery request,CancellationToken cancellationToken)
        {
            var profile = await _identityService.GetUserProfileAsync(request.UserId);
            if (profile is null)
            {
                return Result<GetCurrentUserResponse>.Failure(AuthErrors.UserNotFound);
            }
            var response = new GetCurrentUserResponse
            {
                UserId = request.UserId,
                Email = profile.Value.Email,
                FullName = profile.Value.FullName,
                PreferredLanguage = profile.Value.PreferredLanguage,
                IsActive = profile.Value.IsActive
            };
            return Result<GetCurrentUserResponse>.Success(response);
        }
    }
}
