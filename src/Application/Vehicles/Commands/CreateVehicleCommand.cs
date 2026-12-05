using Application.Common.Interfaces;
using Application.Vehicles.Exceptions;
using Domain.Vehicles;
using LanguageExt;
using MediatR;

namespace Application.Vehicles.Commands;

public record CreateVehicleCommand : IRequest<Either<VehicleException, Vehicle>>
{
    public required string Name { get; init; }
    public required decimal PricePerDay { get; init; }
    public required Guid UserId { get; init; }
    public bool IsActive { get; init; } = true;
    public string Description { get; init; } = string.Empty;
}

public class CreateVehicleCommandHandler(IVehicleRepository vehicleRepository) :
    IRequestHandler<CreateVehicleCommand, Either<VehicleException, Vehicle>>
{
    public async Task<Either<VehicleException, Vehicle>> Handle(
        CreateVehicleCommand request, 
        CancellationToken cancellationToken)
    {
        var existingVehicle = await vehicleRepository.GetByName(request.Name, cancellationToken);

        return await existingVehicle.MatchAsync(
            v => Task.FromResult<Either<VehicleException, Vehicle>>(
                new VehicleAlreadyExistsException(v.Name)),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<VehicleException, Vehicle>> CreateEntity(
        CreateVehicleCommand vehicle, 
        CancellationToken cancellationToken)
    {
        var id = VehicleId.New();
        
        try
        {
            var newVehicle = Vehicle.Create(
                id,
                vehicle.Name,
                vehicle.PricePerDay,
                vehicle.UserId,
                vehicle.IsActive,
                vehicle.Description);

            return await vehicleRepository.AddAsync(newVehicle, cancellationToken);
        }
        catch (Exception ex)
        {
            return new VehicleUnhandledException(id, ex);
        }
    }
}