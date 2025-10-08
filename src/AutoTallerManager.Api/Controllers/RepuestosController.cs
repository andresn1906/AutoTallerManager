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
public class RepuestosController : ControllerBase
{
    private readonly IRepuestoService _repuestoService;

    public RepuestosController(IRepuestoService repuestoService)
    {
        _repuestoService = repuestoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RepuestoDto>>> Get()
    {
        var repuestos = await _repuestoService.GetAllAsync();
        return Ok(repuestos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RepuestoDto>> Get(int id)
    {
        var repuesto = await _repuestoService.GetByIdAsync(id);
        return Ok(repuesto);
    }

    [HttpGet("stock-bajo")]
    public async Task<ActionResult<IEnumerable<RepuestoDto>>> GetStockBajo()
    {
        var repuestos = await _repuestoService.GetStockBajoAsync();
        return Ok(repuestos);
    }

    [HttpPost]
    public async Task<ActionResult<RepuestoDto>> Post([FromBody] CreateRepuestoDto createDto)
    {
        var repuesto = await _repuestoService.CreateAsync(createDto);
        return CreatedAtAction(nameof(Get), new { id = repuesto.Id }, repuesto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateRepuestoDto updateDto)
    {
        await _repuestoService.UpdateAsync(id, updateDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repuestoService.DeleteAsync(id);
        return NoContent();
    }
}