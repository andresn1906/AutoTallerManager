using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Cliente> ClienteRepository { get; }
    IGenericRepository<Vehiculo> VehiculoRepository { get; }
    IGenericRepository<OrdenServicio> OrdenServicioRepository { get; }
    IGenericRepository<Repuesto> RepuestoRepository { get; }
    IGenericRepository<DetalleOrden> DetalleOrdenRepository { get; }
    IGenericRepository<Factura> FacturaRepository { get; }
    IGenericRepository<Usuario> UsuarioRepository { get; }
    
    Task<int> CommitAsync();
    Task RollbackAsync();
}