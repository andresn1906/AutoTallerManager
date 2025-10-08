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
public class ClientesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ClientesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> Get()
    {
        var clientes = await _unitOfWork.ClienteRepository.GetAllAsync();
        var clientesDto = clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Telefono = c.Telefono,
            Email = c.Email,
            FechaCreacion = c.FechaCreacion,
            TotalVehiculos = c.Vehiculos.Count
        });

        return Ok(clientesDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteDto>> Get(int id)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        var clienteDto = new ClienteDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Telefono = cliente.Telefono,
            Email = cliente.Email,
            FechaCreacion = cliente.FechaCreacion,
            TotalVehiculos = cliente.Vehiculos.Count
        };

        return Ok(clienteDto);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Post([FromBody] CreateClienteDto createDto)
    {
        var cliente = new Cliente
        {
            Nombre = createDto.Nombre,
            Telefono = createDto.Telefono,
            Email = createDto.Email,
            FechaCreacion = DateTime.UtcNow
        };

        var clienteCreado = await _unitOfWork.ClienteRepository.AddAsync(cliente);
        
        var clienteDto = new ClienteDto
        {
            Id = clienteCreado.Id,
            Nombre = clienteCreado.Nombre,
            Telefono = clienteCreado.Telefono,
            Email = clienteCreado.Email,
            FechaCreacion = clienteCreado.FechaCreacion,
            TotalVehiculos = 0
        };

        return CreatedAtAction(nameof(Get), new { id = clienteDto.Id }, clienteDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateClienteDto updateDto)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrEmpty(updateDto.Nombre))
            cliente.Nombre = updateDto.Nombre;
        
        if (!string.IsNullOrEmpty(updateDto.Telefono))
            cliente.Telefono = updateDto.Telefono;
        
        if (!string.IsNullOrEmpty(updateDto.Email))
            cliente.Email = updateDto.Email;

        cliente.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.ClienteRepository.UpdateAsync(cliente);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _unitOfWork.ClienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        await _unitOfWork.ClienteRepository.DeleteAsync(cliente);
        return NoContent();
    }
}