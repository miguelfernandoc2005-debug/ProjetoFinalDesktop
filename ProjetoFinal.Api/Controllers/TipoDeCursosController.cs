using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Application.Services; // ICursosLookupService ou ICursoLookupService
using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Infrastructure.Persistence;

namespace ProjetoFinal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipoDeCursosController : ControllerBase
    {
        private readonly ICursoLookupService _lookup;
        private readonly AppDbContext _ctx;

        public TipoDeCursosController(ICursoLookupService lookup, AppDbContext ctx)
        {
            _lookup = lookup;
            _ctx = ctx;
        }

        [HttpGet] // GET api/tipodecursos
        public async Task<ActionResult<object>> Get(CancellationToken ct)
        {
            var items = await _lookup.GetTiposCursoAsync(ct);
            return Ok(items.Select(x => new { x.Id, x.Nome }));
        }

        [HttpGet("{id:int}")] // GET api/tipodecursos/{id}
        public async Task<ActionResult<object>> GetById(int id, CancellationToken ct)
        {
            var tipo = await _ctx.TiposCurso.FindAsync(new object?[] { id }, ct);
            if (tipo is null) return NotFound();
            return Ok(new { tipo.Id, tipo.Nome, tipo.Descricao });
        }

        [HttpPost] // POST api/tipodecursos
        public async Task<IActionResult> Create([FromBody] TipoCursoCreateDto dto, CancellationToken ct)
        {
            var tipoCurso = new TipoCurso { Nome = dto.Nome, Descricao = dto.Descricao };
            _ctx.TiposCurso.Add(tipoCurso);
            await _ctx.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = tipoCurso.Id }, new { tipoCurso.Id, tipoCurso.Nome });
        }

        [HttpPut("{id:int}")] // PUT api/tipodecursos/{id}
        public async Task<IActionResult> Update(int id, [FromBody] TipoCursoUpdateDto dto, CancellationToken ct)
        {
            if (id != dto.Id) return BadRequest("Id da rota e do corpo não conferem.");

            var existing = await _ctx.TiposCurso.FindAsync(new object?[] { id }, ct);
            if (existing is null) return NotFound();

            existing.Nome = dto.Nome;
            existing.Descricao = dto.Descricao;

            _ctx.TiposCurso.Update(existing);
            await _ctx.SaveChangesAsync(ct);

            return NoContent();
        }

        [HttpDelete("{id:int}")] // DELETE api/tipodecursos/{id}
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var tipoCurso = await _ctx.TiposCurso.FindAsync(new object?[] { id }, ct);
            if (tipoCurso is null) return NotFound();

            // Regra: não permitir deleção se houver cursos associados
            var hasCursos = await _ctx.Cursos.AnyAsync(c => c.IdTipoCurso == id, ct);
            if (hasCursos)
            {
                return BadRequest("Não é possível apagar o tipo de curso pois existem cursos vinculados.");
            }

            _ctx.TiposCurso.Remove(tipoCurso);
            await _ctx.SaveChangesAsync(ct);

            return NoContent();
        }
    }
}
