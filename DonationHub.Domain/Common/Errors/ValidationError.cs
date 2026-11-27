using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Common.Errors
{
    public sealed record ValidationError : Error
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; }
        public ValidationError(Error error,IReadOnlyDictionary<string, string[]> errors)
            : base(error.Code, error.Message, error.Type)
        {
            Errors = errors;
        }
    }
}
