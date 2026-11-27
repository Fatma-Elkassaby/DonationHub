using DonationHub.Domain.Common.Results;
using MediatR;
namespace DonationHub.Application.Features.Authentication.Commands.RefreshToken
{
    public sealed record RefreshTokenCommand(
        string RefreshToken
    ) : IRequest<Result<RefreshTokenResponse>>;
}
