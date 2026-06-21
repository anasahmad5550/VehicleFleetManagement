using FleetManagement.Application.DTOs;
using FluentValidation;

namespace FleetManagement.Application.Validation;

public class CreateVehicleDtoValidator : AbstractValidator<CreateVehicleDto>
{
    public CreateVehicleDtoValidator()
    {
        RuleFor(x => x.Make).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Year)
            .InclusiveBetween(1900, DateTime.UtcNow.Year + 1)
            .WithMessage("Year must be a valid four-digit year.");
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.Color).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Vin)
            .NotEmpty().WithMessage("VIN is required.")
            .Length(11, 17).WithMessage("VIN must be between 11 and 17 characters.");
        RuleFor(x => x.Mileage).GreaterThanOrEqualTo(0).WithMessage("Mileage cannot be negative.");
        RuleFor(x => x.FuelType).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be a positive value.");
    }
}

public class UpdateVehicleDtoValidator : AbstractValidator<UpdateVehicleDto>
{
    public UpdateVehicleDtoValidator()
    {
        RuleFor(x => x.Make).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Year).InclusiveBetween(1900, DateTime.UtcNow.Year + 1);
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.Color).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Vin).NotEmpty().Length(11, 17);
        RuleFor(x => x.Mileage).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FuelType).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
