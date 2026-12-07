using Application.Common.Interfaces;
using Domain.Vehicles;

namespace Infrastructure.Persistence.Repositories;

public class VehicleImageRepository(ApplicationDbContext context) : IVehicleImageRepository
{
    public async Task<VehicleImage> AddAsync(VehicleImage image, CancellationToken cancellationToken)
    {
        await context.VehicleImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }
}