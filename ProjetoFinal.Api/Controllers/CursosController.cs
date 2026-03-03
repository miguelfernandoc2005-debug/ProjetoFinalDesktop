using Microsoft.AspNetCore.Mvc;
using ProjetoFinal.Application.Abstractions.Repositories;
using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Filters;
using ProjetoFinal.Application.Services;
using ProjetoFinal.Domain.Entities;

namespace ProjetoFinal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // => api/cursos
    public class CursosController : ControllerBase
    {
        private readonly ICursoQueryService _service;
        private readonly ICursoRepository _repo;

        public CursosController(ICursoQueryService service, ICursoRepository repo)
        {
            _service = service;
            _repo = repo;
        }

        /// <summary>Consulta paginada com filtros/ordenação.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<CursoDto>>> Get([FromQuery] CursoFilter filter, CancellationToken ct)
        {
            var result = await _service.SearchAsync(filter, ct);

            // Cabeçalho para total de itens (usado pelo front-end)
            Response.Headers["X-Total-Count"] = result.Total.ToString();

            return Ok(result);
        }

        /// <summary>Consulta por ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CursoDto>> GetById(int id, CancellationToken ct)
        {
            var c = await _repo.GetByIdAsync(id, ct);
            if (c is null) return NotFound();

            var dto = new CursoDto(
                c.Id,
                c.Nome,
                c.Descricao,
                c.ImagemCapaUrl,
                c.CargaHoraria,
                c.DataDeCriacao,
                c.IdMateria,
                c.Materia?.Nome ?? string.Empty,
                c.IdTipoCurso,
                c.TipoCurso?.Nome ?? string.Empty
            );

            return Ok(dto);
        }

        [HttpPost]
        [DisableRequestSizeLimit]
        public async Task<ActionResult<CursoDto>> Create([FromBody] CursoCreateDto dto, CancellationToken ct)
        {
            var curso = new Curso
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                ImagemCapaUrl = dto.ImagemCapaUrl,
                CargaHoraria = dto.CargaHoraria,
                IdMateria = dto.IdMateria,
                IdTipoCurso = dto.IdTipoCurso,
                DataDeCriacao = DateTime.UtcNow
            };

            await _repo.AddAsync(curso, ct);

            var createdDto = new CursoDto(
                curso.Id,
                curso.Nome,
                curso.Descricao,
                curso.ImagemCapaUrl,
                curso.CargaHoraria,
                curso.DataDeCriacao,
                curso.IdMateria,
                curso.Materia?.Nome ?? string.Empty,
                curso.IdTipoCurso,
                curso.TipoCurso?.Nome ?? string.Empty
            );

            return CreatedAtAction(nameof(GetById), new { id = curso.Id }, createdDto);
        }

        [HttpPut("{id:int}")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Update(int id, [FromBody] CursoUpdateDto dto, CancellationToken ct)
        {
            if (id != dto.Id) return BadRequest("Id da rota e do corpo não conferem.");

            var existing = await _repo.GetByIdAsync(dto.Id, ct);
            if (existing is null) return NotFound();

            existing.Nome = dto.Nome;
            existing.Descricao = dto.Descricao;
            existing.ImagemCapaUrl = dto.ImagemCapaUrl;
            existing.CargaHoraria = dto.CargaHoraria;
            existing.IdMateria = dto.IdMateria;
            existing.IdTipoCurso = dto.IdTipoCurso;

            await _repo.UpdateAsync(existing, ct);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var curso = await _repo.GetByIdAsync(id, ct);
            if (curso is null)
            {
                return NotFound();
            }
                await _repo.DeleteAsync(id, ct);
                return NoContent();
        }

    }
}

