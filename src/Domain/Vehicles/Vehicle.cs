namespace Domain.Vehicles;

public class Vehicle
{
    public VehicleId Id { get; }
    public string Name { get; private set; }
    public decimal PricePerDay { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public string Description { get; private set; }
    public ICollection<VehicleCategory> Categories { get; private set; } = [];
    public ICollection<VehicleImage> Images { get; private set; } = [];
    public VehicleAttributes Attributes { get; private set; } = VehicleAttributes.Empty();    private Vehicle(VehicleId id, string name, decimal pricePerDay, Guid userId, bool isActive, DateTime createdAt, string description, DateTime? updatedAt) =>
        (Id, Name, PricePerDay, UserId, IsActive, CreatedAt, Description, UpdatedAt) = (id, name, pricePerDay, userId, isActive, createdAt, description, updatedAt);

    public static Vehicle Create(
        VehicleId id,
        string name,
        decimal pricePerDay,
        Guid userId,
        bool isActive,
        string description,
        VehicleAttributes? attributes = null) =>
        new(id, name, pricePerDay, userId, isActive, DateTime.UtcNow, description, null)
        {
            Attributes = attributes ?? VehicleAttributes.Empty()
        };

    public void UpdateDetails(string name, decimal pricePerDay, bool isActive, string description, VehicleAttributes? attributes = null)
    {
        Name = name;
        PricePerDay = pricePerDay;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
        Description = description;
        Attributes = attributes ?? VehicleAttributes.Empty();
    }
}