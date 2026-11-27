using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Abstractions.Services;
using DonationHub.Application.Features.Authentication.Commands.Login;
using DonationHub.Application.Features.Authentication.Errors;
using Moq;
using FluentAssertions;

namespace DonationHub.UnitTests.Application.Tests.Authentication.Login
{
    public sealed class LoginCommandHandlerTests
    {
        private readonly Mock<IIdentityService> _identityServiceMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<TimeProvider> _timeProviderMock;
        private readonly LoginCommandHandler _handler;
        public LoginCommandHandlerTests()
        {
            _identityServiceMock = new Mock<IIdentityService>();
            _tokenServiceMock = new Mock<ITokenService>();
            _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _timeProviderMock = new Mock<TimeProvider>();

            _handler = new LoginCommandHandler(
                _identityServiceMock.Object,
                _tokenServiceMock.Object,
                _refreshTokenRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _timeProviderMock.Object);
        }

        [Fact]
        public async Task Handle_WhenEmailDoesNotExist_ShouldReturnInvalidCredentials()
        {
            var command = new LoginCommand(
                "unknown@example.com",
                "Strong123");

            _identityServiceMock
                .Setup(x => x.GetUserIdByEmailAsync(command.Email))
                .ReturnsAsync((Guid?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(AuthErrors.InvalidCredentials);

            _identityServiceMock.Verify(
                x => x.CheckPasswordAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Handle_WhenPasswordIsIncorrect_ShouldReturnInvalidCredentials()
        {
            var userId = Guid.NewGuid();

            var command = new LoginCommand(
                "user@example.com",
                "WrongPassword123");

            _identityServiceMock
                .Setup(x => x.GetUserIdByEmailAsync(command.Email))
                .ReturnsAsync(userId);

            _identityServiceMock
                .Setup(x => x.CheckPasswordAsync(command.Email, command.Password))
                .ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(AuthErrors.InvalidCredentials);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
