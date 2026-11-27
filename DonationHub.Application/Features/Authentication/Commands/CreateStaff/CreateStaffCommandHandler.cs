using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Errors;
using DonationHub.Domain.Common.Enums;
using DonationHub.Domain.Common.Results;
using MediatR;
using System.Security.Cryptography;

namespace DonationHub.Application.Features.Authentication.Commands.CreateStaff
{
    public sealed class CreateStaffCommandHandler
        : IRequestHandler<CreateStaffCommand, Result<CreateStaffResponse>>
    {
        private readonly IIdentityService _identityService;
        public CreateStaffCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<Result<CreateStaffResponse>> Handle(CreateStaffCommand request,CancellationToken cancellationToken)
        {
            var role = Enum.Parse<UserRole>(request.Role.Trim(), true);
            if (await _identityService.EmailExistsAsync(request.Email))
            {
                return Result<CreateStaffResponse>.Failure(
                    AuthErrors.EmailAlreadyExists);
            }
            var temporaryPassword = GenerateTemporaryPassword();
            var result = await _identityService.CreateUserAsync(
                request.Email,
                request.FullName,
                temporaryPassword,
                "en");
            if (result.UserId is null)
            {
                if (result.Errors.Contains("DuplicateEmail"))
                {
                    return Result<CreateStaffResponse>.Failure(AuthErrors.EmailAlreadyExists);
                }
                return Result<CreateStaffResponse>.Failure(AuthErrors.StaffCreationFailed);
            }
            var roleAdded = await _identityService.AddToRoleAsync(result.UserId.Value,role);
            if (!roleAdded)
            {
                var userDeleted = await _identityService.DeleteUserAsync(result.UserId.Value);
                if (!userDeleted)
                {
                    return Result<CreateStaffResponse>.Failure(
                        AuthErrors.RoleAssignmentAndCleanupFailed);
                }
                return Result<CreateStaffResponse>.Failure(
                    AuthErrors.RoleAssignmentFailed);
            }
            var response = new CreateStaffResponse
            {
                UserId = result.UserId.Value,
                Email = request.Email,
                FullName = request.FullName,
                Role = role.ToString(),
                TemporaryPassword = temporaryPassword
            };
            return Result<CreateStaffResponse>.Success(response);
        }

        private static string GenerateTemporaryPassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "123456789";

            const string allCharacters =upper + lower + digits;
            var password = new List<char>
            {
                upper[RandomNumberGenerator.GetInt32(upper.Length)],
                lower[RandomNumberGenerator.GetInt32(lower.Length)],
                digits[RandomNumberGenerator.GetInt32(digits.Length)]
            };
            for (int i = 0; i < 9; i++)
            {
                password.Add(
                    allCharacters[RandomNumberGenerator.GetInt32(allCharacters.Length)]);
            }
            for (int i = password.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (password[i], password[j]) = (password[j], password[i]);
            }
            return new string(password.ToArray());
        }
    }
}
