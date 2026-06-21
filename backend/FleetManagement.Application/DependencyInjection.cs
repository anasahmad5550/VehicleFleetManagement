using FleetManagement.Application.Services;
using FleetManagement.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FleetManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssemblyContaining<CreateVehicleDtoValidator>();

        return services;
    }
}
