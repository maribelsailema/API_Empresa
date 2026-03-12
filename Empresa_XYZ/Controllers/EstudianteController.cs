using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Empresa_XYZ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly EstudianteService _service;

        public EstudianteController(EstudianteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Estudiante>>> GetAll()
            => await _service.GetAllAsync();


        [HttpGet("{id}")]
        public async Task<ActionResult<Estudiante>> GetById(int id)
        {
            var e = await _service.GetByIdAsync(id);
            return e == null ? NotFound() : Ok(e);
        }


        [HttpPost]
        public async Task<ActionResult<Estudiante>> Create(Estudiante estudiante)
        {
            var created = await _service.CreateAsync(estudiante);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Estudiante estudiante)
        {
            await _service.UpdateAsync(id, estudiante);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}