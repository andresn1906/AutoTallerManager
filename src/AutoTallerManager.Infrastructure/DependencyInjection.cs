using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Infrastructure.Data;
using AutoTallerManager.Infrastructure.Repositories;
using AutoTallerManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoTallerManager.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? 
                "Server=(localdb)\\mssqllocaldb;Database=AutoTallerManager;Trusted_Connection=true;TrustServerCertificate=true;";
            
            // SQL Server
            services.AddDbContext<AutoTallerDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Services
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<IRepuestoService, RepuestoService>();
            services.AddScoped<IOrdenServicioService, OrdenServicioService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}