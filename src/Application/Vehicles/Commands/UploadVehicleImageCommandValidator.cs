using FluentValidation;

namespace Application.Vehicles.Commands;

public class UploadVehicleImageCommandValidator : AbstractValidator<UploadVehicleImageCommand>
{
    public UploadVehicleImageCommandValidator()
    {
        RuleFor(v => v.VehicleId)
            .NotEmpty().WithMessage("VehicleId is required");
        
        RuleFor(v => v.OriginalFileName)
            .NotEmpty().WithMessage("File name is required");
        
        RuleFor(v => v.Content)
            .NotNull().WithMessage("Photo is required");
    }
}