using DonationHub.Domain.Common.Errors;
namespace DonationHub.Domain.Common.Results
{
    public sealed class Result<T> : Result, IResult<Result<T>>
    {
        private readonly T? _value;

        internal Result(T? value, bool isSuccess, Error error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public T Value
        {
            get
            {
                if (IsSuccess)
                {
                    return _value!;
                }

                throw new InvalidOperationException(
                    "Failure result has no value.");
            }
        }

        public static Result<T> Success(T value) =>
            new(value, true, Error.None);

        public static new Result<T> Failure(Error error) =>
            new(default, false, error); 

        public static new Result<T> ValidationFailure(ValidationError error) =>
            new(default, false, error);
    }
}
