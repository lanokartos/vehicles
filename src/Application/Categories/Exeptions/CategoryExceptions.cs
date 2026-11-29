namespace Application.Categories.Exeptions;

public abstract class CategoryExceptions(string message) : Exception(message);

public class CategoryAlreadyExistsException(Guid id)
    : CategoryExceptions($"The category {id} is already exists.");

public class CategoryNotFoundException(Guid id, string name)
    : CategoryExceptions($"The category id: {id} and name: {name} was not found.");

public class UnhandledCategoryException(string message)
    : CategoryExceptions($"Unhandled category: {message}.");