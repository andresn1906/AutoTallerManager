using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces.Services;

public interface IOrdenServicioService
{
    Task<OrdenServicioDto> GetByIdAsync(int id);
    Task<IEnumerable<OrdenServicioDto>> GetAllAsync();
    Task<OrdenServicioDto> CreateAsync(CreateOrdenServicioDto createDto);
    Task UpdateAsync(int id, UpdateOrdenServicioDto updateDto);
    Task DeleteAsync(int id);
    Task<FacturaDto> GenerarFacturaAsync(int ordenServicioId);
}