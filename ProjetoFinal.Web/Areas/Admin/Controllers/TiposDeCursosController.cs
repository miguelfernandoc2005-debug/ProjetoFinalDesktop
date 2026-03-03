using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Infrastructure.Persistence;
using ProjetoFinal.Application.Services;

namespace ProjetoFinal.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class TiposDeCursosController : Controller
    {
        private readonly ITipoDeCursosApiClient _api;
        private readonly ICursoApiClient _cursoApi;

        public TiposDeCursosController(ITipoDeCursosApiClient api, ICursoApiClient cursoApi)
        {
            _api = api;
            _cursoApi = cursoApi;
        }

        // GET: Admin/TiposDeCursos
        public async Task<IActionResult> Index()
        {
            var tipos = await _api.GetAllAsync();
            return View(tipos);
        }

        // GET: Admin/TiposDeCursos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var tipo = await _api.GetByIdAsync(id);
            if (tipo == null) return NotFound();

            // Buscar cursos vinculados
            var filter = new ProjetoFinal.Application.Filters.CursoFilter { IdTipoCurso = id, PageSize = 100 };
            var result = await _cursoApi.SearchAsync(filter);
            ViewBag.Cursos = result?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

            return View(tipo);
        }

        // GET: Admin/TiposDeCursos/Create
        public IActionResult Create() => View();

        // POST: Admin/TiposDeCursos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjetoFinal.Application.DTOs.TipoCursoCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _api.CreateAsync(dto);
                TempData["Success"] = "Tipo de curso criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao criar tipo de curso: " + ex.Message;
                return View(dto);
            }
        }

        // GET: Admin/TiposDeCursos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var tipo = await _api.GetByIdAsync(id);
            if (tipo == null) return NotFound();

            var updateDto = new ProjetoFinal.Application.DTOs.TipoCursoUpdateDto(tipo.Id, tipo.Nome, tipo.Descricao);
            return View(updateDto);
        }

        // POST: Admin/TiposDeCursos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjetoFinal.Application.DTOs.TipoCursoUpdateDto dto)
        {
            if (id != dto.Id) return NotFound();
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _api.UpdateAsync(dto);
                TempData["Success"] = "Tipo de curso atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao atualizar tipo de curso: " + ex.Message;
                return View(dto);
            }
        }

        // GET: Admin/TiposDeCursos/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var tipo = await _api.GetByIdAsync(id);
            if (tipo == null) return NotFound();

            return View(tipo);
        }

        // POST: Admin/TiposDeCursos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _api.DeleteAsync(id);
                TempData["Success"] = "Tipo de curso removido com sucesso!";
            }
            catch (Exception ex)
            {
                // Mensagem amigável para restrição de integridade
                if (ex.Message.Contains("400")) 
                    TempData["Error"] = "Não é possível apagar pois existem cursos vinculados a este tipo.";
                else
                    TempData["Error"] = "Erro ao remover tipo de curso: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
