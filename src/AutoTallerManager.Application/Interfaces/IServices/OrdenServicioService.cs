using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Application.Services;

public class OrdenServicioService : IOrdenServicioService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrdenServicioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrdenServicioDto> CreateAsync(CreateOrdenServicioDto createDto)
    {
        var vehiculo = await _unitOfWork.VehiculoRepository.GetByIdAsync(createDto.VehiculoId);
        if (vehiculo == null)
            throw new KeyNotFoundException($"Vehículo con ID {createDto.VehiculoId} no encontrado");

        var ordenServicio = new OrdenServicio
        {
            FechaIngreso = createDto.FechaIngreso,
            TipoServicio = createDto.TipoServicio,
            DescripcionProblema = createDto.DescripcionProblema,
            CostoManoObra = createDto.CostoManoObra,
            VehiculoId = createDto.VehiculoId,
            UsuarioMecanicoId = createDto.UsuarioMecanicoId,
            FechaEstimadaEntrega = CalcularFechaEstimadaEntrega(createDto.TipoServicio),
            Estado = EstadoOrden.Pendiente
        };

        var ordenCreada = await _unitOfWork.OrdenServicioRepository.AddAsync(ordenServicio);
        await _unitOfWork.CommitAsync();

        return MapToDto(ordenCreada, vehiculo);
    }

    public async Task<OrdenServicioDto> GetByIdAsync(int id)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(id);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {id} no encontrada");

        var vehiculo = await _unitOfWork.VehiculoRepository.GetByIdAsync(orden.VehiculoId);
        return MapToDto(orden, vehiculo);
    }

    public async Task<IEnumerable<OrdenServicioDto>> GetAllAsync()
    {
        var ordenes = await _unitOfWork.OrdenServicioRepository.GetAllAsync();
        var ordenesDto = new List<OrdenServicioDto>();

        foreach (var orden in ordenes)
        {
            var vehiculo = await _unitOfWork.VehiculoRepository.GetByIdAsync(orden.VehiculoId);
            ordenesDto.Add(MapToDto(orden, vehiculo));
        }

        return ordenesDto;
    }

    public async Task UpdateAsync(int id, UpdateOrdenServicioDto updateDto)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(id);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {id} no encontrada");

        if (!string.IsNullOrEmpty(updateDto.TrabajoRealizado))
            orden.TrabajoRealizado = updateDto.TrabajoRealizado;

        if (updateDto.CostoManoObra.HasValue)
            orden.CostoManoObra = updateDto.CostoManoObra.Value;

        if (!string.IsNullOrEmpty(updateDto.Estado) && 
            Enum.TryParse<EstadoOrden>(updateDto.Estado, out var estado))
        {
            orden.Estado = estado;
        }

        orden.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.OrdenServicioRepository.UpdateAsync(orden);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(id);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {id} no encontrada");

        if (!orden.PuedeSerCancelada())
            throw new InvalidOperationException("No se puede eliminar una orden en estado completada o facturada");

        await _unitOfWork.OrdenServicioRepository.DeleteAsync(orden);
        await _unitOfWork.CommitAsync();
    }

    public async Task<FacturaDto> GenerarFacturaAsync(int ordenServicioId)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(ordenServicioId);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {ordenServicioId} no encontrada");

        if (orden.Estado != EstadoOrden.Completada)
            throw new InvalidOperationException("Solo se pueden generar facturas para órdenes completadas");

        var costoManoObra = orden.CostoManoObra;
        var subtotal = costoManoObra;
        var impuestos = subtotal * 0.16m;
        var total = subtotal + impuestos;

        orden.Estado = EstadoOrden.Facturada;
        orden.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.OrdenServicioRepository.UpdateAsync(orden);
        await _unitOfWork.CommitAsync();

        return new FacturaDto
        {
            OrdenServicioId = ordenServicioId,
            FechaEmision = DateTime.UtcNow,
            SubtotalRepuestos = 0,
            CostoManoObra = costoManoObra,
            Impuestos = impuestos,
            Total = total
        };
    }

    private DateTime CalcularFechaEstimadaEntrega(string tipoServicio)
    {
        return tipoServicio.ToLower() switch
        {
            "mantenimiento preventivo" => DateTime.UtcNow.AddDays(1),
            "reparación" => DateTime.UtcNow.AddDays(3),
            "diagnóstico" => DateTime.UtcNow.AddDays(1),
            _ => DateTime.UtcNow.AddDays(2)
        };
    }

    private OrdenServicioDto MapToDto(OrdenServicio orden, Vehiculo? vehiculo)
    {
        return new OrdenServicioDto
        {
            Id = orden.Id,
            FechaIngreso = orden.FechaIngreso,
            FechaEstimadaEntrega = orden.FechaEstimadaEntrega,
            TipoServicio = orden.TipoServicio,
            DescripcionProblema = orden.DescripcionProblema,
            TrabajoRealizado = orden.TrabajoRealizado,
            CostoManoObra = orden.CostoManoObra,
            Estado = orden.Estado.ToString(),
            Total = orden.CalcularTotal(),
            VehiculoId = orden.VehiculoId,
            UsuarioMecanicoId = orden.UsuarioMecanicoId,
            VehiculoInfo = vehiculo != null ? $"{vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Ano})" : "N/A",
            DetallesOrden = new List<DetalleOrdenDto>() // Vacío por ahora
        };
    }
}