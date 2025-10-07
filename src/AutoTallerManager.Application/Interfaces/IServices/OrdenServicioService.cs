using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Application.Services;

public class OrdenServicioService : IOrdenServicioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrdenServicioService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OrdenServicioDto> CreateAsync(CreateOrdenServicioDto createDto)
    {
        // Validar que el vehículo existe
        var vehiculo = await _unitOfWork.VehiculoRepository.GetByIdAsync(createDto.VehiculoId);
        if (vehiculo == null)
            throw new KeyNotFoundException($"Vehículo con ID {createDto.VehiculoId} no encontrado");

        // Validar que el mecánico existe
        var mecanico = await _unitOfWork.UsuarioRepository.GetByIdAsync(createDto.UsuarioMecanicoId);
        if (mecanico == null)
            throw new KeyNotFoundException($"Mecánico con ID {createDto.UsuarioMecanicoId} no encontrado");

        // Validar stock de repuestos
        foreach (var detalle in createDto.DetallesOrden)
        {
            var repuesto = await _unitOfWork.RepuestoRepository.GetByIdAsync(detalle.RepuestoId);
            if (repuesto == null)
                throw new KeyNotFoundException($"Repuesto con ID {detalle.RepuestoId} no encontrado");
            
            if (repuesto.CantidadStock < detalle.Cantidad)
                throw new InvalidOperationException($"Stock insuficiente para el repuesto {repuesto.Descripcion}");
        }

        var ordenServicio = _mapper.Map<OrdenServicio>(createDto);
        ordenServicio.FechaEstimadaEntrega = CalcularFechaEstimadaEntrega(createDto.TipoServicio);

        // Reservar repuestos del inventario
        foreach (var detalle in createDto.DetallesOrden)
        {
            var repuesto = await _unitOfWork.RepuestoRepository.GetByIdAsync(detalle.RepuestoId);
            repuesto!.CantidadStock -= detalle.Cantidad;
            await _unitOfWork.RepuestoRepository.UpdateAsync(repuesto);
        }

        var ordenCreada = await _unitOfWork.OrdenServicioRepository.AddAsync(ordenServicio);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<OrdenServicioDto>(ordenCreada);
    }

    public async Task<OrdenServicioDto> GetByIdAsync(int id)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(id);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {id} no encontrada");

        return _mapper.Map<OrdenServicioDto>(orden);
    }

    public async Task<IEnumerable<OrdenServicioDto>> GetAllAsync()
    {
        var ordenes = await _unitOfWork.OrdenServicioRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<OrdenServicioDto>>(ordenes);
    }

    public async Task UpdateAsync(int id, UpdateOrdenServicioDto updateDto)
    {
        var orden = await _unitOfWork.OrdenServicioRepository.GetByIdAsync(id);
        if (orden == null)
            throw new KeyNotFoundException($"Orden de servicio con ID {id} no encontrada");

        _mapper.Map(updateDto, orden);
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

        var factura = new Factura
        {
            OrdenServicioId = ordenServicioId,
            FechaEmision = DateTime.UtcNow,
            SubtotalRepuestos = orden.DetallesOrden.Sum(d => d.Cantidad * d.PrecioUnitario),
            CostoManoObra = orden.CostoManoObra,
            Impuestos = 0.16m, // 16% IVA
            Total = orden.CalcularTotal() * 1.16m
        };

        orden.Estado = EstadoOrden.Facturada;
        
        var facturaCreada = await _unitOfWork.FacturaRepository.AddAsync(factura);
        await _unitOfWork.OrdenServicioRepository.UpdateAsync(orden);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<FacturaDto>(facturaCreada);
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
}