namespace Domain.Vehicles;

public class Category
{
    public CategoryId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt  { get; }
    public ICollection<VehicleCategory>? Vehicles { get; private set; } = [];
    private Category(CategoryId id, string name, DateTime createdAt) =>
    (Id, Name, CreatedAt) = (id, name, createdAt);
    public static Category Create(CategoryId id, string name) => new(id, name, DateTime.UtcNow);
}