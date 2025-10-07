using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoTallerManager.Infrastructure.Data;

public class AutoTallerDbContext : DbContext
{
    public AutoTallerDbContext(DbContextOptions<AutoTallerDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Vehiculo> Vehiculos { get; set; }
    public DbSet<OrdenServicio> OrdenesServicio { get; set; }
    public DbSet<Repuesto> Repuestos { get; set; }
    public DbSet<DetalleOrden> DetallesOrden { get; set; }
    public DbSet<Factura> Facturas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Telefono).HasMaxLength(20);
            entity.Property(c => c.Email).HasMaxLength(100);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Marca).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Modelo).IsRequired().HasMaxLength(50);
            entity.Property(v => v.VIN).IsRequired().HasMaxLength(17);
            entity.HasIndex(v => v.VIN).IsUnique();

            entity.HasOne(v => v.Cliente)
            .WithMany(c => c.Vehiculos)
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdenServicio>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.TipoServicio).IsRequired().HasMaxLength(50);
            entity.Property(o => o.DescripcionProblema).IsRequired().HasMaxLength(500);
            entity.Property(o => o.TrabajoRealizado).HasMaxLength(1000);
            entity.Property(o => o.CostoManoObra).HasPrecision(18, 2);

            entity.HasOne(o => o.Vehiculo)
            .WithMany(v => v.OrdenesServicio)
            .HasForeignKey(o => o.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(o => o.Mecanico)
            .WithMany()
            .HasForeignKey(o => o.UsuarioMecanicoId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Repuesto>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Codigo).IsRequired().HasMaxLength(50);
            entity.Property(r => r.Descripcion).IsRequired().HasMaxLength(200);
            entity.Property(r => r.PrecioUnitario).HasPrecision(18, 2);
            entity.HasIndex(r => r.Codigo).IsUnique();
        });

        modelBuilder.Entity<DetalleOrden>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.PrecioUnitario).HasPrecision(18, 2);

            entity.HasOne(d => d.OrdenServicio)
            .WithMany(o => o.DetallesOrden)
            .HasForeignKey(d => d.OrdenServicioId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Repuesto)
            .WithMany()
            .HasForeignKey(d => d.RepuestoId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.SubtotalRepuestos).HasPrecision(18, 2);
            entity.Property(f => f.CostoManoObra).HasPrecision(18, 2);
            entity.Property(f => f.Impuestos).HasPrecision(18, 2);
            entity.Property(f => f.Total).HasPrecision(18, 2);
            entity.HasOne(f => f.OrdenServicio)
            .WithOne(o => o.Factura)
            .HasForeignKey<Factura>(f => f.OrdenServicioId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
        });
    }
}