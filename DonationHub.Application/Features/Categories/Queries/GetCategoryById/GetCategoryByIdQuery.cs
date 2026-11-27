using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.Queries.GetCategoryById
{
    public sealed record GetCategoryByIdQuery(Guid Id)
        : IRequest<Result<GetCategoryByIdResponse>>;
}
