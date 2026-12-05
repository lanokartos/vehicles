using Application.Common.Interfaces;
using Application.Vehicles.Exceptions;
using Domain.Vehicles;
using LanguageExt;
using MediatR;

namespace Application.Vehicles.Commands;

public record UpdateVehicleCommand : IRequest<Either<VehicleException, Vehicle>>
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required decimal PricePerDay { get; init; }
    public bool IsActive { get; init; } = true;
    public string Description { get; init; } = string.Empty;
}

public class UpdateVehicleCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<UpdateVehicleCommand, Either<VehicleException, Vehicle>>
{
    public async Task<Either<VehicleException, Vehicle>> Handle(
        UpdateVehicleCommand request, 
        CancellationToken cancellationToken)
    {
        var vehicleToUpdateId = new VehicleId(request.Id);

        var existingVehicle = await vehicleRepository.GetById(vehicleToUpdateId, cancellationToken);

        return await existingVehicle.MatchAsync(
            v => CheckDuplicates(v, request, cancellationToken),
            () => Task.FromResult<Either<VehicleException, Vehicle>>(
                new VehicleNotFoundException(vehicleToUpdateId)));
    }
    
    private async Task<Either<VehicleException, Vehicle>> CheckDuplicates(
        Vehicle vehicle,
        UpdateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        var duplicateVehicle = await vehicleRepository.GetByName(request.Name, cancellationToken);

        return await duplicateVehicle.MatchAsync(
            duplicate => duplicate.Id != vehicle.Id
                ? Task.FromResult<Either<VehicleException, Vehicle>>(
                    new VehicleAlreadyExistsException(request.Name))
                : UpdateEntity(vehicle, request, cancellationToken),
            () => UpdateEntity(vehicle, request, cancellationToken));
    }

    private async Task<Either<VehicleException, Vehicle>> UpdateEntity(
        Vehicle vehicle,
        UpdateVehicleCommand updateVehicle,
        CancellationToken cancellationToken)
    {
        try
        {
            vehicle.UpdateDetails(
                updateVehicle.Name,
                updateVehicle.PricePerDay,
                updateVehicle.IsActive,
                updateVehicle.Description);

            return await vehicleRepository.Update(vehicle, cancellationToken);
        }
        catch (Exception ex)
        {
            return new VehicleUnhandledException(vehicle.Id, ex);
        }
    }
}