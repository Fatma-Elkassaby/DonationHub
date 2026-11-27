using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.RemoveCategoryDescription
{
    public sealed record RemoveCategoryDescriptionCommand(
        Guid Id,
        string Language
    ) : IRequest<Result>;
}
