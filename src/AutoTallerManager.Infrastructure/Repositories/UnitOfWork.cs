using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Infrastructure.Data;
using AutoTallerManager.Infrastructure.Repositories;

namespace AutoTallerManager.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AutoTallerDbContext _context;
    private bool _disposed = false;

    public UnitOfWork(AutoTallerDbContext context)
    {
        _context = context;
    }

    // Repositories
    private IGenericRepository<Cliente> _clienteRepository;
    private IGenericRepository<Vehiculo> _vehiculoRepository;
    private IGenericRepository<OrdenServicio> _ordenServicioRepository;
    private IGenericRepository<Repuesto> _repuestoRepository;

    public IGenericRepository<Cliente> ClienteRepository =>
        _clienteRepository ??= new GenericRepository<Cliente>(_context);

    public IGenericRepository<Vehiculo> VehiculoRepository =>
        _vehiculoRepository ??= new GenericRepository<Vehiculo>(_context);

    public IGenericRepository<OrdenServicio> OrdenServicioRepository =>
        _ordenServicioRepository ??= new GenericRepository<OrdenServicio>(_context);

    public IGenericRepository<Repuesto> RepuestoRepository =>
        _repuestoRepository ??= new GenericRepository<Repuesto>(_context);

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }
}