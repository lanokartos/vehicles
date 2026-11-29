namespace Domain.Vehicles;

public class VehicleAttributes
{
    public string? Brand { get; private set; }
    public int? Year { get; private set; }
    public string? FuelType { get; private set; }
    public string? Transmission { get; private set; }

    private VehicleAttributes(string? brand, int? year, string? fuelType, string? transmission) =>
        (Brand, Year, FuelType, Transmission) = (brand, year, fuelType, transmission);
    
    public static VehicleAttributes Empty() => new(null, null, null, null);
    
    public static VehicleAttributes Create(string? brand, int? year, string? fuelType, string? transmission) =>
        new(brand, year, fuelType, transmission);
}