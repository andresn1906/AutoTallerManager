using Microsoft.EntityFrameworkCore;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Infrastructure.Data
{
    public class AutoTallerDbContext : DbContext
    {
        public AutoTallerDbContext(DbContextOptions<AutoTallerDbContext> options) : base(options)
        {
        }

        // Tus DbSets aquí (mantén igual)
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        // ... resto de DbSets

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Tus configuraciones (mantén igual)
        }
    }
}