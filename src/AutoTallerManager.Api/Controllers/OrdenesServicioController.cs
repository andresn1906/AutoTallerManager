using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdenesServicioController : ControllerBase
{
    private readonly IOrdenServicioService _ordenServicioService;

    public OrdenesServicioController(IOrdenServicioService ordenServicioService)
    {
        _ordenServicioService = ordenServicioService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdenServicioDto>>> Get()
    {
        var ordenes = await _ordenServicioService.GetAllAsync();
        return Ok(ordenes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdenServicioDto>> Get(int id)
    {
        var orden = await _ordenServicioService.GetByIdAsync(id);
        return Ok(orden);
    }

    [HttpPost]
    public async Task<ActionResult<OrdenServicioDto>> Post([FromBody] CreateOrdenServicioDto createDto)
    {
        var orden = await _ordenServicioService.CreateAsync(createDto);
        return CreatedAtAction(nameof(Get), new { id = orden.Id }, orden);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateOrdenServicioDto updateDto)
    {
        await _ordenServicioService.UpdateAsync(id, updateDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _ordenServicioService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/generar-factura")]
    public async Task<ActionResult<FacturaDto>> GenerarFactura(int id)
    {
        var factura = await _ordenServicioService.GenerarFacturaAsync(id);
        return Ok(factura);
    }
}