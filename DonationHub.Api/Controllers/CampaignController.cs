using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.Commands.RemoveCampaignBanner;
using DonationHub.Application.Features.Campaigns.Commands.SetCampaignBanner;
using DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign;
using DonationHub.Application.Features.Campaigns.Queries.GetAllCampaigns;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Queries.GetCompletedCampaigns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DonationHub.Api.Controllers
{

    [ApiController]
    [Route("api/campaigns")]
    public class CampaignController : ControllerBase
    {
        private readonly IMediator _mediator;
        private Guid CurrentUserId => Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in claims"));

        public CampaignController(IMediator mediator)
        {
            _mediator = mediator;
        }
        private string GetLanguage()
        {
            var language = Request.Headers.AcceptLanguage.ToString();

            return language.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
                ? "ar"
                : "en";
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCampaignCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                command with { CreatedByUserId = CurrentUserId },cancellationToken);
            if (result.IsFailure)
                return result.ToActionResult(HttpContext);
            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },result.Value);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllCampaignsQuery(GetLanguage()), cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCampaignByIdQuery(id, GetLanguage()), cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id,UpdateCampaignCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { CampaignId = id },cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpGet("success-stories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCompletedCampaigns(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCompletedCampaignsQuery(GetLanguage()), cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete( Guid id,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteCampaignCommand(id),cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPut("{id:guid}/banner")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetBanner(Guid id,SetCampaignBannerCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { CampaignId = id },cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpDelete("{id:guid}/banner")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveBanner(Guid id,RemoveCampaignBannerCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { CampaignId = id },cancellationToken);
            return result.ToActionResult(HttpContext);
        }

    }

}
