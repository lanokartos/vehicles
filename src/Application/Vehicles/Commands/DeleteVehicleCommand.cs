using Application.Common.Interfaces;
using Application.Vehicles.Exceptions;
using Domain.Vehicles;
using LanguageExt;
using MediatR;

namespace Application.Vehicles.Commands;

public record DeleteVehicleCommand : IRequest<Either<VehicleException, Vehicle>>
{
    public required Guid Id { get; init; }
}

public class DeleteVehicleCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<DeleteVehicleCommand, Either<VehicleException, Vehicle>>
{
    public async Task<Either<VehicleException, Vehicle>> Handle(
        DeleteVehicleCommand request, 
        CancellationToken cancellationToken)
    {
        var vehicleId = new VehicleId(request.Id);
        var existingVehicle = await vehicleRepository.GetById(vehicleId, cancellationToken);

        return await existingVehicle.MatchAsync(
            v => DeleteEntity(v, cancellationToken),
            () => Task.FromResult<Either<VehicleException, Vehicle>>(
                new VehicleNotFoundException(vehicleId)));
    }
    
    private async Task<Either<VehicleException, Vehicle>> DeleteEntity(
        Vehicle vehicle, 
        CancellationToken cancellationToken)
    {
        try
        {
            await vehicleRepository.Delete(vehicle, cancellationToken);
            return vehicle;
        }
        catch(Exception ex)
        {
            return new VehicleUnhandledException(vehicle.Id, ex);
        }
    }
}