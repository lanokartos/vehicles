using Application.Common.Interfaces;
using Application.Vehicles.Exceptions;
using Domain.Vehicles;
using LanguageExt;
using MediatR;

namespace Application.Vehicles.Commands;

public record UploadVehicleImageCommand : IRequest<Either<VehicleException, VehicleImage>>
{
    public required Guid VehicleId { get; init; }
    public required string OriginalFileName { get; init; }
    public required Stream Content { get; init; }
}

public class UploadVehicleImageHandler(
    IVehicleRepository vehicleRepository, 
    IVehicleImageRepository vehicleImageRepository) 
    : IRequestHandler<UploadVehicleImageCommand, Either<VehicleException, VehicleImage>>
{
    public async Task<Either<VehicleException, VehicleImage>> Handle(
        UploadVehicleImageCommand request,
        CancellationToken cancellationToken)
    {
        var vehicleId = new VehicleId(request.VehicleId);
        var vehicle = await vehicleRepository.GetById(vehicleId, cancellationToken);

        return await vehicle.MatchAsync(
            v => UploadImage(request, cancellationToken),
            () => Task.FromResult<Either<VehicleException, VehicleImage>>(
                new VehicleNotFoundException(vehicleId)));
    }

    private async Task<Either<VehicleException, VehicleImage>> UploadImage(
        UploadVehicleImageCommand request, 
        CancellationToken cancellationToken)
    {
        var imageId = VehicleImageId.New();
        var vehicleIdType = new VehicleId(request.VehicleId);
        
        try
        {
            var extension = Path.GetExtension(request.OriginalFileName);
            var filePath = $"{request.VehicleId}/{imageId}{extension}";

            var image = VehicleImage.Create(imageId, request.OriginalFileName, vehicleIdType);
            await vehicleImageRepository.AddAsync(image, cancellationToken);
            return image;
        }
        catch (Exception ex)
        {
            return new VehicleUnhandledException(vehicleIdType, ex);
        }
    }
}