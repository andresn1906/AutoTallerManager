using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.API.Controllers
{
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
        public async Task<ActionResult<IEnumerable<Repuesto>>> GetRepuestos()
        {
            var repuestos = await _repuestoService.GetAllRepuestosAsync();
            return Ok(repuestos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Repuesto>> GetRepuesto(int id)
        {
            var repuesto = await _repuestoService.GetRepuestoByIdAsync(id);
            if (repuesto == null)
                return NotFound();
            
            return Ok(repuesto);
        }

        [HttpPost]
        public async Task<ActionResult<Repuesto>> CreateRepuesto(Repuesto repuesto)
        {
            var createdRepuesto = await _repuestoService.CreateRepuestoAsync(repuesto);
            return CreatedAtAction(nameof(GetRepuesto), new { id = createdRepuesto.Id }, createdRepuesto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRepuesto(int id, Repuesto repuesto)
        {
            if (id != repuesto.Id)
                return BadRequest();
            
            await _repuestoService.UpdateRepuestoAsync(repuesto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRepuesto(int id)
        {
            await _repuestoService.DeleteRepuestoAsync(id);
            return NoContent();
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] int cantidad)
        {
            await _repuestoService.UpdateStockRepuestoAsync(id, cantidad);
            return NoContent();
        }
    }
}