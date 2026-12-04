using Domain.Vehicles;

namespace Application.Categories.Exceptions;

public abstract class CategoryException(string message, Exception? innerException = null) 
    : Exception(message, innerException);

public class CategoryAlreadyExistsException(CategoryId id)
    : CategoryException($"The category {id} is already exists.");

public class CategoryNotFoundException(CategoryId id)
    : CategoryException($"The category id: {id} was not found.");

public class UnhandledCategoryException(CategoryId categoryId, Exception innerException)
    : CategoryException($"Unexpected error occurred for category '{categoryId}'", innerException);