using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Commands.CreateStaff
{
    public sealed record CreateStaffCommand(
        string Email,
        string FullName,
        string Role
    ) : IRequest<Result<CreateStaffResponse>>;
}
