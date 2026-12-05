using Domain.Vehicles;

namespace Application.Vehicles.Exceptions;

public abstract class VehicleException(string message, Exception? innerException = null) 
    : Exception(message, innerException);

public class VehicleNotFoundException(VehicleId id) 
    : VehicleException($"Vehicle with id '{id}' was not found");

public class VehicleAlreadyExistsException(string name) 
    : VehicleException($"Vehicle with name '{name}' already exists");

public class VehicleUnhandledException(VehicleId vehicleId, Exception innerException) 
    : VehicleException($"Unexpected error occurred for vehicle '{vehicleId}'", innerException);

public class VehicleCategoriesNotFoundException(IReadOnlyCollection<CategoryId> categories)
    : VehicleException($"Category [{string.Join(", ", categories)}] was not found")
{
    public IReadOnlyCollection<CategoryId> CategoryList { get; } = categories;
}
    
public class VehicleImageException()
    : VehicleException($"Vehicle image was not found");