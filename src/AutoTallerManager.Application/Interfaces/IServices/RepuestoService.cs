using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Services;

public class RepuestoService : IRepuestoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RepuestoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<RepuestoDto> GetByIdAsync(int id)
    {
        var repuesto = await _unitOfWork.RepuestoRepository.GetByIdAsync(id);
        if (repuesto == null)
            throw new KeyNotFoundException($"Repuesto con ID {id} no encontrado");

        return _mapper.Map<RepuestoDto>(repuesto);
    }

    public async Task<IEnumerable<RepuestoDto>> GetAllAsync()
    {
        var repuestos = await _unitOfWork.RepuestoRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<RepuestoDto>>(repuestos);
    }

    public async Task<RepuestoDto> CreateAsync(CreateRepuestoDto createDto)
    {
        var repuesto = _mapper.Map<Repuesto>(createDto);
        var repuestoCreado = await _unitOfWork.RepuestoRepository.AddAsync(repuesto);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<RepuestoDto>(repuestoCreado);
    }

    public async Task UpdateAsync(int id, UpdateRepuestoDto updateDto)
    {
        var repuesto = await _unitOfWork.RepuestoRepository.GetByIdAsync(id);
        if (repuesto == null)
            throw new KeyNotFoundException($"Repuesto con ID {id} no encontrado");

        _mapper.Map(updateDto, repuesto);
        repuesto.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.RepuestoRepository.UpdateAsync(repuesto);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repuesto = await _unitOfWork.RepuestoRepository.GetByIdAsync(id);
        if (repuesto == null)
            throw new KeyNotFoundException($"Repuesto con ID {id} no encontrado");

        await _unitOfWork.RepuestoRepository.DeleteAsync(repuesto);
        await _unitOfWork.CommitAsync();
    }

    public async Task<IEnumerable<RepuestoDto>> GetStockBajoAsync()
    {
        var repuestos = await _unitOfWork.RepuestoRepository.GetAllAsync();
        var stockBajo = repuestos.Where(r => r.CantidadStock <= r.StockMinimo);
        return _mapper.Map<IEnumerable<RepuestoDto>>(stockBajo);
    }
}