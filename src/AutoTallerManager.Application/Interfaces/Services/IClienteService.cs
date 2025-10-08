using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces.Services;

public interface IClienteService
{
    Task<ClienteDto> GetByIdAsync(int id);
    Task<PagedResponseDto<ClienteDto>> GetPagedAsync(int pageNumber, int pageSize, string? search = null);
    Task<ClienteDto> CreateAsync(CreateClienteDto createDto);
    Task UpdateAsync(int id, UpdateClienteDto updateDto);
    Task DeleteAsync(int id);
}