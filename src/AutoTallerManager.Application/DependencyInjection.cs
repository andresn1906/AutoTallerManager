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
        // Services
        services.AddScoped<IOrdenServicioService, OrdenServicioService>();
        
        return services;
    }
}