using Microsoft.AspNetCore.Mvc;
using ProjetoFinal.Web.Models;
using ProjetoFinal.Application.Services;
using ProjetoFinal.Application.Filters;
using ProjetoFinal.Application.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Json;

namespace ProjetoFinal.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICursoApiClient _cursoApi;
    private readonly IMateriaApiClient _materiaApi;
    private readonly ITipoDeCursosApiClient _tipoCursoApi;
    private readonly HttpClient _http;
    private readonly ILogger<HomeController> _log;

    public HomeController(
        ICursoApiClient cursoApi,
        IMateriaApiClient materiaApi,
        ITipoDeCursosApiClient tipoCursoApi,
        HttpClient http,
        ILogger<HomeController> log)
    {
        _cursoApi = cursoApi;
        _materiaApi = materiaApi;
        _tipoCursoApi = tipoCursoApi;
        _http = http;
        _log = log;
    }

    private async Task<CursoPageVm> BuildVm(CursoFilterVm filterVm, CancellationToken ct)
    {
        if (filterVm.Page < 1) filterVm.Page = 1;
        if (filterVm.PageSize < 1 || filterVm.PageSize > 48) filterVm.PageSize = 12;

        var filter = new CursoFilter
        {
            IdMateria = filterVm.IdMateria,
            IdTipoCurso = filterVm.IdTipoCurso,
            Q = filterVm.Q,
            SortBy = filterVm.SortBy,
            Desc = filterVm.Desc,
            Page = filterVm.Page,
            PageSize = filterVm.PageSize
        };

        var materias = await _materiaApi.GetAllAsync(ct);
        var tipos = await _tipoCursoApi.GetAllAsync(ct);

        return new CursoPageVm
        {
            Filter = filterVm,
            Materias = materias?.Select(m => (m.Id, m.Nome)).ToList() ?? new List<(int, string)>(),
            TiposCurso = tipos?.Select(t => (t.Id, t.Nome)).ToList() ?? new List<(int, string)>(),
            PageResult = await _cursoApi.SearchAsync(filter, ct)
        };
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CursoFilterVm filter, string? section, CancellationToken ct)
    {
        var vm = await BuildVm(filter, ct);

        var destaquesResult = await _cursoApi.SearchAsync(new CursoFilter { Page = 1, PageSize = 100 }, ct);
        vm.Destaques = destaquesResult?.Items ?? Array.Empty<CursoDto>();

        ViewBag.Section = section;
        return View(vm);
    }

    // ================================= AUTH VIA API =================================

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginVm { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            // Pega a URL da API do Program.cs via config seria o ideal, mas vamos usar a base address configurada no HttpClient injetado.
            // No Program.cs configuramos o BaseAddress para as outras APIs, então usaremos o mesmo prefixo.
            var loginDto = new LoginDto(model.Email, model.Password);
            
            // Note: _http.BaseAddress já deve estar configurado no Program.cs
            var response = await _http.PostAsJsonAsync("api/auth/login", loginDto);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Credenciais inválidas ou erro na API.");
                return View(model);
            }

            var loginResult = await response.Content.ReadFromJsonAsync<LoginApiResponse>();
            if (loginResult == null)
            {
                ModelState.AddModelError("", "Falha ao processar resposta da API.");
                return View(model);
            }

            // Cria os Claims baseados na resposta da API (Roles inclusas)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResult.User),
                new Claim(ClaimTypes.Email, loginResult.User)
            };

            foreach (var role in loginResult.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            });

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Erro no login");
            ModelState.AddModelError("", "Erro de conexão com o servidor de autenticação.");
            return View(model);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // DTO auxiliar para ler a resposta da API
    public record LoginApiResponse(string Message, string User, string[] Roles);

    // =================================================================================

    [HttpGet]
    public Task<IActionResult> Cursos([FromQuery] CursoFilterVm filter, CancellationToken ct)
        => Index(filter, "cursos", ct);

    [HttpGet]
    public Task<IActionResult> Materias(CancellationToken ct)
        => Index(new CursoFilterVm(), "materias", ct);

    [HttpGet]
    public Task<IActionResult> TiposCurso(CancellationToken ct)
        => Index(new CursoFilterVm(), "tiposCurso", ct);
}
