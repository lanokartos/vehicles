namespace Domain.Vehicles;

public class VehicleCategory
{
    public VehicleId VehicleId  { get; }
    public CategoryId CategoryId { get; }
    public Vehicle? Vehicle { get; private set; }
    public Category? Category { get; private set; }
    private VehicleCategory(VehicleId vehicleId, CategoryId categoryId) => 
    (VehicleId, CategoryId) = (vehicleId, categoryId);
    
    public static VehicleCategory Create(VehicleId vehicleId, CategoryId categoryId) => 
        new(vehicleId, categoryId);
}