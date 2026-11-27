using DonationHub.Application.Features.Authentication.Commands.Register;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application.Tests.Authentication.Register
{
    public sealed class RegisterCommandValidatorTests
    {
        private readonly RegisterCommandValidator _validator;
        public RegisterCommandValidatorTests()
        {
            _validator = new RegisterCommandValidator();
        }

        [Fact]
        public void Validate_WhenPasswordIsShort_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { Password = "Ab1" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Validate_WhenPasswordHasNoUppercaseLetter_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { Password = "password123" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Validate_WhenPasswordHasNoLowercaseLetter_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { Password = "PASSWORD123" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Validate_WhenPasswordHasNoDigit_ShouldHaveValidationError()
        {
            var command = CreateValidCommand() with { Password = "PasswordABC" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        private static RegisterCommand CreateValidCommand()
        {
            return new RegisterCommand(
                Email: "test@example.com",
                FullName: "Test User",
                Password: "Strong123",
                PreferredLanguage: "en");
        }
    }
}
