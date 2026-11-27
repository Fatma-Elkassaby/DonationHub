using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public sealed class GetCampaignByIdQueryValidator : AbstractValidator<GetCampaignByIdQuery>
    {
        public GetCampaignByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Campaign ID is required.");
        }
    }
}
