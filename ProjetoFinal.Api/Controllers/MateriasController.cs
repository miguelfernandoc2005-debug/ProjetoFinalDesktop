using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Application.Abstractions.Repositories;
using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Infrastructure.Persistence;

namespace ProjetoFinal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // => api/materias
    public class MateriasController : ControllerBase
    {
        private readonly IMateriaRepository _repo;
        private readonly AppDbContext _ctx;

        public MateriasController(IMateriaRepository repo, AppDbContext ctx)
        {
            _repo = repo;
            _ctx = ctx;
        }

        // GET api/materias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> Get(CancellationToken ct)
        {
            var items = await _repo.GetAllAsync(ct);
            return Ok(items.Select(x => new { x.Id, x.Nome }));
        }

        // GET api/materias/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetById(int id, CancellationToken ct)
        {
            var materia = await _repo.GetByIdAsync(id, ct);
            if (materia is null) return NotFound();

            return Ok(new { materia.Id, materia.Nome });
        }

        // POST api/materias
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MateriaCreateDto dto, CancellationToken ct)
        {
            var materia = new Materia { Nome = dto.Nome };
            await _repo.AddAsync(materia, ct);

            return CreatedAtAction(nameof(GetById), new { id = materia.Id }, new { materia.Id, materia.Nome });
        }

        // PUT api/materias/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MateriaUpdateDto dto, CancellationToken ct)
        {
            if (id != dto.Id) return BadRequest("Id da rota e do corpo não conferem.");

            var existing = await _repo.GetByIdAsync(id, ct);
            if (existing is null) return NotFound();

            existing.Nome = dto.Nome;
            await _repo.UpdateAsync(existing, ct);

            return NoContent();
        }

        // DELETE api/materias/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var materia = await _repo.GetByIdAsync(id, ct);
            if (materia is null) return NotFound();

            // Validação: impedir deleção se houver cursos vinculados
            var hasCursos = await _ctx.Cursos.AnyAsync(c => c.IdMateria == id, ct);
            if (hasCursos)
            {
                return BadRequest("Não é possível apagar a matéria pois existem cursos vinculados.");
            }

            await _repo.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
