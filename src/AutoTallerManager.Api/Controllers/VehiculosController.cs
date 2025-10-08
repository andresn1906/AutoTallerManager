using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiculosController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public VehiculosController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehiculoDto>>> Get()
    {
        var vehiculos = await _unitOfWork.VehiculoRepository.GetAllAsync();
        var vehiculosDto = new List<VehiculoDto>();

        foreach (var vehiculo in vehiculos)
        {
            var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(vehiculo.ClienteId);
            vehiculosDto.Add(new VehiculoDto
            {
                Id = vehiculo.Id,
                Marca = vehiculo.Marca,
                Modelo = vehiculo.Modelo,
                Ano = vehiculo.Ano,
                VIN = vehiculo.VIN,
                Kilometraje = vehiculo.Kilometraje,
                ClienteId = vehiculo.ClienteId,
                ClienteNombre = cliente?.Nombre
            });
        }

        return Ok(vehiculosDto);
    }

    [HttpPost]
    public async Task<ActionResult<VehiculoDto>> Post([FromBody] CreateVehiculoDto createDto)
    {
        // Verificar que el cliente existe
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(createDto.ClienteId);
        if (cliente == null)
        {
            return BadRequest("El cliente especificado no existe");
        }

        var vehiculo = new Vehiculo
        {
            Marca = createDto.Marca,
            Modelo = createDto.Modelo,
            Ano = createDto.Ano,
            VIN = createDto.VIN,
            Kilometraje = createDto.Kilometraje,
            ClienteId = createDto.ClienteId,
            FechaCreacion = DateTime.UtcNow
        };

        var vehiculoCreado = await _unitOfWork.VehiculoRepository.AddAsync(vehiculo);
        
        var vehiculoDto = new VehiculoDto
        {
            Id = vehiculoCreado.Id,
            Marca = vehiculoCreado.Marca,
            Modelo = vehiculoCreado.Modelo,
            Ano = vehiculoCreado.Ano,
            VIN = vehiculoCreado.VIN,
            Kilometraje = vehiculoCreado.Kilometraje,
            ClienteId = vehiculoCreado.ClienteId,
            ClienteNombre = cliente.Nombre
        };

        return CreatedAtAction(nameof(Get), new { id = vehiculoDto.Id }, vehiculoDto);
    }
}