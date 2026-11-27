using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.SetCategoryDescription
{
    public sealed record SetCategoryDescriptionCommand(
        Guid Id,
        string Language,
        string Description
    ) : IRequest<Result>;
}
