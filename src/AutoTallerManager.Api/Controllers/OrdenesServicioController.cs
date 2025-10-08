using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.API.Controllers
{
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
        public async Task<ActionResult<IEnumerable<OrdenServicio>>> GetOrdenesServicio()
        {
            var ordenes = await _ordenServicioService.GetAllOrdenesServicioAsync();
            return Ok(ordenes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrdenServicio>> GetOrdenServicio(int id)
        {
            var orden = await _ordenServicioService.GetOrdenServicioByIdAsync(id);
            if (orden == null)
                return NotFound();
            
            return Ok(orden);
        }

        [HttpPost]
        public async Task<ActionResult<OrdenServicio>> CreateOrdenServicio(OrdenServicio ordenServicio)
        {
            var createdOrden = await _ordenServicioService.CreateOrdenServicioAsync(ordenServicio);
            return CreatedAtAction(nameof(GetOrdenServicio), new { id = createdOrden.Id }, createdOrden);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrdenServicio(int id, OrdenServicio ordenServicio)
        {
            if (id != ordenServicio.Id)
                return BadRequest();
            
            await _ordenServicioService.UpdateOrdenServicioAsync(ordenServicio);
            return NoContent();
        }

        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(int id, [FromBody] string estado)
        {
            await _ordenServicioService.UpdateEstadoOrdenAsync(id, estado);
            return NoContent();
        }
    }
}