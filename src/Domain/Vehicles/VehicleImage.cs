namespace Domain.Vehicles;

public class VehicleImage
{
    public VehicleImageId Id { get; }
    public string OriginalName { get; private set; }
    public VehicleId VehicleId  { get; }
    public Vehicle? Vehicle { get; private set; }
    private VehicleImage(VehicleImageId id, string originalName, VehicleId vehicleId) =>
    (Id, OriginalName, VehicleId) = (id, originalName, vehicleId);

    public static VehicleImage Create(VehicleImageId id, string originalName, VehicleId vehicleId) =>
        new(id, originalName, vehicleId);
}