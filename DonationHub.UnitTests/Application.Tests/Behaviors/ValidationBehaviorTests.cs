using DonationHub.Application.Behaviors;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using FluentAssertions;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Application.Tests.Behaviors
{
    public sealed class ValidationBehaviorTests
    {
        [Fact]
        public async Task Handle_WhenValidationFails_ShouldReturnValidationFailureWithoutCallingNext()
        {
            var request = new TestRequest("");

            var validator = new InlineValidator<TestRequest>();
            validator.RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.");

            var behavior = new ValidationBehavior<TestRequest, Result>(
                new[] { validator });

            var nextCalled = false;

            RequestHandlerDelegate<Result> next = _ =>
            {
                nextCalled = true;
                return Task.FromResult(Result.Success());
            };

            var result = await behavior.Handle(
                request,
                next,
                CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().BeOfType<ValidationError>();

            var validationError = (ValidationError)result.Error;

            validationError.Errors.Should().ContainKey(nameof(TestRequest.Name));
            nextCalled.Should().BeFalse();
        }

        private sealed record TestRequest(string Name) : IRequest<Result>;
    }
}
