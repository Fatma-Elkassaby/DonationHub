using DonationHub.Api.Extensions;
using DonationHub.Application.Features.Categories.Commands.CreateCategory;
using DonationHub.Application.Features.Categories.Commands.DeleteCategory;
using DonationHub.Application.Features.Categories.Commands.RemoveCategoryDescription;
using DonationHub.Application.Features.Categories.Commands.SetCategoryDescription;
using DonationHub.Application.Features.Categories.Commands.UpdateCategory;
using DonationHub.Application.Features.Categories.Queries.GetAllCategories;
using DonationHub.Application.Features.Categories.Queries.GetCategoryById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllCategoriesQuery(),cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id),cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCategoryCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (result.IsFailure)
                return result.ToActionResult(HttpContext);
            return CreatedAtAction(
                nameof(GetById),new { id = result.Value },new { id = result.Value });
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                command with { Id = id },
                cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand(id),cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpPut("{id:guid}/description")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetDescription( Guid id,SetCategoryDescriptionCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { Id = id }, cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [HttpDelete("{id:guid}/description")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveDescription(Guid id,RemoveCategoryDescriptionCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { Id = id }, cancellationToken);
            return result.ToActionResult(HttpContext);
        }
    }
}
