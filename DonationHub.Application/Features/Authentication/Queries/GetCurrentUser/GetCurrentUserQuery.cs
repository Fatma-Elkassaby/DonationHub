using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Queries.GetCurrentUser
{
    public sealed record GetCurrentUserQuery(
        Guid UserId
    ) : IRequest<Result<GetCurrentUserResponse>>;
}
