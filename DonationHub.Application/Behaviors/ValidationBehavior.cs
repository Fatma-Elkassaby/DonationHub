using DonationHub.Application.Errors;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using FluentValidation;
using MediatR;

namespace DonationHub.Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
         where TRequest : notnull
         where TResponse : IResult<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!validators.Any())
                return await next(cancellationToken);
            var results = await Task.WhenAll(validators.Select(v =>v.ValidateAsync(new ValidationContext<TRequest>(request),cancellationToken)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();
            if (failures.Count != 0)
            {
                var errors = failures.GroupBy(f => f.PropertyName).ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());
                var validationError = new ValidationError(ValidationErrors.Failed,errors);
                return TResponse.ValidationFailure(validationError);
            }
            return await next(cancellationToken);
        }
    }
}
