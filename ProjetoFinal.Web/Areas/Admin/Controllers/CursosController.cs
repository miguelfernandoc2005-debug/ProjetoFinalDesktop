using Microsoft.AspNetCore.Mvc;
using ProjetoFinal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using ProjetoFinal.Application.Services;
using ProjetoFinal.Infrastructure.Services;

namespace ProjetoFinal.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class CursosController : Controller
    {
        private readonly ICursoApiClient _api;
        private readonly IMateriaApiClient _materiaApi;
        private readonly ITipoDeCursosApiClient _tipoCursoApi;
        private readonly IWebHostEnvironment _env;

        public CursosController(ICursoApiClient api, IMateriaApiClient materiaApi, ITipoDeCursosApiClient tipoCursoApi, IWebHostEnvironment env)
        {
            _api = api;
            _materiaApi = materiaApi;
            _tipoCursoApi = tipoCursoApi;
            _env = env;
        }

        // 🔹 LISTAGEM
        public async Task<IActionResult> Index()
        {
            var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = 1000 };
            var result = await _api.SearchAsync(filter);
            return View(result?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>());
        }

        // 🔹 DETALHES
        public async Task<IActionResult> Details(int id)
        {
            var curso = await _api.GetByIdAsync(id);
            if (curso == null) return NotFound();
            return View(curso);
        }

        // 🔹 CRIAÇÃO
        public async Task<IActionResult> Create()
        {
            var materias = await _materiaApi.GetAllAsync();
            var tipos = await _tipoCursoApi.GetAllAsync();
            ViewBag.Materias = new SelectList(materias, "Id", "Nome");
            ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Create(ProjetoFinal.Application.DTOs.CursoCreateDto dto, IFormFile? imagemUpload)
        {
            if (!ModelState.IsValid)
            {
                var materias = await _materiaApi.GetAllAsync();
                var tipos = await _tipoCursoApi.GetAllAsync();
                ViewBag.Materias = new SelectList(materias, "Id", "Nome");
                ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome");
                return View(dto);
            }

            try
            {
                if (imagemUpload != null && imagemUpload.Length > 0)
                {
                    dto = dto with { ImagemCapaUrl = await SalvarImagemAsync(imagemUpload) };
                }

                await _api.CreateAsync(dto);
                TempData["Success"] = "Curso criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao criar curso: " + ex.Message;
                var materias = await _materiaApi.GetAllAsync();
                var tipos = await _tipoCursoApi.GetAllAsync();
                ViewBag.Materias = new SelectList(materias, "Id", "Nome");
                ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome");
                return View(dto);
            }
        }

        // 🔹 EDIÇÃO
        public async Task<IActionResult> Edit(int id)
        {
            var curso = await _api.GetByIdAsync(id);
            if (curso == null) return NotFound();

            var materias = await _materiaApi.GetAllAsync();
            var tipos = await _tipoCursoApi.GetAllAsync();

            ViewBag.Materias = new SelectList(materias, "Id", "Nome", curso.IdMateria);
            ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome", curso.IdTipoCurso);
            
            // Mapeia para UpdateDto
            var updateDto = new ProjetoFinal.Application.DTOs.CursoUpdateDto 
            (
                Id: curso.Id, 
                Nome: curso.Nome, 
                Descricao: curso.Descricao, 
                ImagemCapaUrl: curso.ImagemCapaUrl,
                CargaHoraria: curso.CargaHoraria,
                IdMateria: curso.IdMateria ?? 0,
                IdTipoCurso: curso.IdTipoCurso ?? 0
            );
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Edit(int id, ProjetoFinal.Application.DTOs.CursoUpdateDto dto, IFormFile? imagemUpload)
        {
            if (id != dto.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var materias = await _materiaApi.GetAllAsync();
                var tipos = await _tipoCursoApi.GetAllAsync();
                ViewBag.Materias = new SelectList(materias, "Id", "Nome");
                ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome");
                return View(dto);
            }

            try
            {
                if (imagemUpload != null && imagemUpload.Length > 0)
                {
                    dto = dto with { ImagemCapaUrl = await SalvarImagemAsync(imagemUpload) };
                }

                await _api.UpdateAsync(dto);
                TempData["Success"] = "Curso atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao atualizar curso: " + ex.Message;
                var materias = await _materiaApi.GetAllAsync();
                var tipos = await _tipoCursoApi.GetAllAsync();
                ViewBag.Materias = new SelectList(materias, "Id", "Nome");
                ViewBag.TiposCurso = new SelectList(tipos, "Id", "Nome");
                return View(dto);
            }
        }

        // 🔹 EXCLUSÃO
        public async Task<IActionResult> Delete(int id)
        {
            var curso = await _api.GetByIdAsync(id);
            if (curso == null) return NotFound();
            return View(curso);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _api.DeleteAsync(id);
                TempData["Success"] = "Curso excluído com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Erro ao excluir curso: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SalvarImagemAsync(IFormFile arquivo)
        {
            var ext = Path.GetExtension(arquivo.FileName).ToLower();
            if (ext == ".webp")
            {
                throw new Exception("O formato WebP não é permitido. Por favor, use JPG ou PNG.");
            }

            var fileName = Guid.NewGuid().ToString() + ext;
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "cursos");
            
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await arquivo.CopyToAsync(stream);
            }

            return $"/uploads/cursos/{fileName}";
        }
    }
}
