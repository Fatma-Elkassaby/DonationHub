using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.Logout
{
    public sealed record LogoutCommand(
        Guid UserId,
        string RefreshToken
    ) : IRequest<Result>;
}
