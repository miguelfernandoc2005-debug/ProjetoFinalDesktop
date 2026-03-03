using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Infrastructure.Persistence;
using ProjetoFinal.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using ProjetoFinal.Application.Services;

namespace ProjetoFinal.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class MateriasController : Controller
    {
        private readonly IMateriaApiClient _api;
        private readonly ICursoApiClient _cursoApi;

        public MateriasController(IMateriaApiClient api, ICursoApiClient cursoApi)
        {
            _api = api;
            _cursoApi = cursoApi;
        }

        // GET: Admin/Materias
        public async Task<IActionResult> Index()
        {
            var materias = await _api.GetAllAsync();
            return View(materias);
        }

        // GET: Admin/Materias/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var materia = await _api.GetByIdAsync(id);
            if (materia == null) return NotFound();

            // Buscar cursos vinculados
            var filter = new ProjetoFinal.Application.Filters.CursoFilter { IdMateria = id, PageSize = 100 };
            var result = await _cursoApi.SearchAsync(filter);
            ViewBag.Cursos = result?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

            return View(materia);
        }

        // GET: Admin/Materias/Create
        public IActionResult Create() => View();

        // POST: Admin/Materias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjetoFinal.Application.DTOs.MateriaCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _api.CreateAsync(dto);
                TempData["Success"] = "Matéria criada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao criar matéria: " + ex.Message;
                return View(dto);
            }
        }

        // GET: Admin/Materias/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var materia = await _api.GetByIdAsync(id);
            if (materia == null) return NotFound();

            var updateDto = new ProjetoFinal.Application.DTOs.MateriaUpdateDto(materia.Id, materia.Nome);
            return View(updateDto);
        }

        // POST: Admin/Materias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjetoFinal.Application.DTOs.MateriaUpdateDto dto)
        {
            if (id != dto.Id) return NotFound();
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _api.UpdateAsync(dto);
                TempData["Success"] = "Matéria atualizada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao atualizar matéria: " + ex.Message;
                return View(dto);
            }
        }

        // GET: Admin/Materias/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var materia = await _api.GetByIdAsync(id);
            if (materia == null) return NotFound();

            return View(materia);
        }

        // POST: Admin/Materias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _api.DeleteAsync(id);
                TempData["Success"] = "Matéria removida com sucesso!";
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("400"))
                    TempData["Error"] = "Não é possível apagar pois existem cursos vinculados a esta matéria.";
                else
                    TempData["Error"] = "Erro ao remover matéria: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
