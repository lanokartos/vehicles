using Application.Categories.Exceptions;
using Application.Common.Interfaces;
using Domain.Vehicles;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public record CreateCategoryCommand : IRequest<Either<CategoryException, Category>>
{
    public required string Name { get; init; }
}

public class CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var existingCategory = await categoryRepository.GetByName(request.Name, cancellationToken);

        return await existingCategory.MatchAsync(
            c => Task.FromResult<Either<CategoryException, Category>>(
                new CategoryAlreadyExistsException(c.Id)),
            () => CreateEntity(request.Name, cancellationToken));
    }

    private async Task<Either<CategoryException, Category>> CreateEntity(
        string name,
        CancellationToken cancellationToken)
    {
        var categoryId = CategoryId.New();

        try
        {
            var category = Category.Create(categoryId, name);
            return await categoryRepository.AddAsync(category, cancellationToken);
        }
        catch (Exception ex)
        {
            return new UnhandledCategoryException(categoryId, ex);
        }
    }
}