using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces.Services;

public interface IRepuestoService
{
    Task<RepuestoDto> GetByIdAsync(int id);
    Task<IEnumerable<RepuestoDto>> GetAllAsync();
    Task<RepuestoDto> CreateAsync(CreateRepuestoDto createDto);
    Task UpdateAsync(int id, UpdateRepuestoDto updateDto);
    Task DeleteAsync(int id);
    Task<IEnumerable<RepuestoDto>> GetStockBajoAsync();
}