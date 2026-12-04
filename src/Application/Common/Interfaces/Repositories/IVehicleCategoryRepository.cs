using Domain.Vehicles;

namespace Application.Common.Interfaces;

public interface IVehicleCategoryRepository
{
    Task<IReadOnlyList<VehicleCategory>> GetByVehicleId(VehicleId vehicleId, CancellationToken cancellationToken);
    Task AddRangeAsync(IReadOnlyCollection<VehicleCategory> vehicleCategories, CancellationToken cancellationToken);
    Task RemoveRange(IReadOnlyCollection<VehicleCategory> vehicleCategories, CancellationToken cancellationToken);
}