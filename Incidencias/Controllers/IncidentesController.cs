using Incidencias.Log.IncidentesRepository;
using Incidencias.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Incidencias.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Protege toda la API
    public class IncidentesController : ControllerBase
    {
        private readonly IIncidenteRepository _service;

        public IncidentesController(IIncidenteRepository service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIncidentDto dto)
        {
            // ModelState es validado automáticamente por [ApiController], 
            // pero si quisieras control manual, aquí se haría.

            // Extraer ID del usuario desde el Token
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int userId);

            var created = await _service.CreateAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var incident = await _service.GetByIdAsync(id);
            return Ok(incident);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIncidentDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
