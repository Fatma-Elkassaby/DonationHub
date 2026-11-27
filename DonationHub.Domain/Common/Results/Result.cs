using DonationHub.Domain.Common.Errors;
namespace DonationHub.Domain.Common.Results
{
    public class Result : IResult<Result>
    {
        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess != (error == Error.None))
                throw new ArgumentException("Invalid result state.", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public Error Error { get; }

        public static Result Success() =>
            new(true, Error.None);

        public static Result Failure(Error error) =>
            new(false, error);

        public static Result ValidationFailure(ValidationError error) =>
            new(false, error);
    }
}
