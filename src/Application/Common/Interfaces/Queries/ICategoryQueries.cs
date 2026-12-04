using Domain.Vehicles;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface ICategoryQueries
{
    
    Task<Option<Category>> GetById(CategoryId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Category>> GetAll(CancellationToken cancellationToken);
}