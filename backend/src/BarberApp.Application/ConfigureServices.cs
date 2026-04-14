using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using BarberApp.Application.Common.Behaviours;
using MediatR;

namespace BarberApp.Application;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        });

        services.AddScoped<BarberApp.Application.Common.Interfaces.IAvailabilityService, BarberApp.Application.Services.AvailabilityService>();
        services.AddScoped<BarberApp.Application.Common.Interfaces.ISlotService, BarberApp.Application.Services.SlotService>();

        return services;
    }
}
