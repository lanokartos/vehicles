namespace Domain.Vehicles;

public record VehicleImageId(Guid Value)
{
    public static VehicleImageId Empty() => new(Guid.Empty);
    public static VehicleImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}