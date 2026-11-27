using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.Register
{
    public sealed record RegisterCommand(
        string Email,
        string FullName,
        string Password,
        string PreferredLanguage
    ) : IRequest<Result<RegisterResponse>>;
}
