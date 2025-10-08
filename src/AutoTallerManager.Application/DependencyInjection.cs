using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AutoTallerManager.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection));
        
        services.AddScoped<IOrdenServicioService, OrdenServicioService>();
        services.AddScoped<IRepuestoService, RepuestoService>();
        
        return services;
    }
}