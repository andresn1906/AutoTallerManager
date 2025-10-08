using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Infrastructure.Data;
using AutoTallerManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoTallerManager.Infrastructure;

public static class DependencyInjection  // Este se mantiene igual
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AutoTallerDbContext>(options =>
            options.UseInMemoryDatabase("AutoTallerDB"));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}