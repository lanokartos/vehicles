using Domain.Vehicles;

namespace Application.Common.Interfaces;

public interface IVehicleImageRepository
{
    Task<VehicleImage> AddAsync(VehicleImage image, CancellationToken cancellationToken);
}