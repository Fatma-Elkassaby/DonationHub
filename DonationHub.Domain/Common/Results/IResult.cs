using DonationHub.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Common.Results
{
    public interface IResult<TSelf> where TSelf : IResult<TSelf>
    {
        static abstract TSelf ValidationFailure(ValidationError error);
    }
}
