using DonationHub.Application.Abstractions.Repositories;
using DonationHub.Application.Features.Categories.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryCommandHandler
        : IRequestHandler<DeleteCategoryCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository,IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteCategoryCommand request,CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category is null)
                return Result.Failure(CategoryApplicationErrors.NotFound);
            var hasCampaigns = await _categoryRepository.HasCampaignsAsync(request.Id, cancellationToken);
            var deletionResult = category.EnsureCanBeDeleted(hasCampaigns);
            if (deletionResult.IsFailure)
                return deletionResult;
            _categoryRepository.Delete(category);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Success();
        }
    }
}
