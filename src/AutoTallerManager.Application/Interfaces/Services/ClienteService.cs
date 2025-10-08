using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Domain.Entities;
using System.Linq.Expressions;

namespace AutoTallerManager.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ClienteService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ClienteDto> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<PagedResponseDto<ClienteDto>> GetPagedAsync(int pageNumber, int pageSize, string? search = null)
    {
        Expression<Func<Cliente, bool>>? predicate = null;

        if (!string.IsNullOrEmpty(search))
        {
            predicate = c => c.Nombre.Contains(search) || c.Email.Contains(search) || c.Telefono.Contains(search);
        }

        var clientes = predicate != null 
            ? await _unitOfWork.ClienteRepository.GetPagedAsync(predicate, pageNumber, pageSize)
            : await _unitOfWork.ClienteRepository.GetPagedAsync(pageNumber, pageSize);

        var totalRecords = predicate != null
            ? await _unitOfWork.ClienteRepository.CountAsync(predicate)
            : await _unitOfWork.ClienteRepository.CountAsync();

        var clientesDto = _mapper.Map<IEnumerable<ClienteDto>>(clientes);

        return new PagedResponseDto<ClienteDto>(clientesDto, pageNumber, pageSize, totalRecords);
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto createDto)
    {
        var cliente = _mapper.Map<Cliente>(createDto);
        var clienteCreado = await _unitOfWork.ClienteRepository.AddAsync(cliente);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ClienteDto>(clienteCreado);
    }

    public async Task UpdateAsync(int id, UpdateClienteDto updateDto)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

        _mapper.Map(updateDto, cliente);
        cliente.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.ClienteRepository.UpdateAsync(cliente);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

        await _unitOfWork.ClienteRepository.DeleteAsync(cliente);
        await _unitOfWork.CommitAsync();
    }
}