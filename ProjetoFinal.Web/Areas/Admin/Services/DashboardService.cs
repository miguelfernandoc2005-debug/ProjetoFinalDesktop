using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Infrastructure.Persistence;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Application.Services;

namespace ProjetoFinal.Web.Areas.Admin.Services;

public class DashboardService
{
    private readonly ICursoApiClient _cursoApi;
    private readonly IMateriaApiClient _materiaApi;
    // Nota: Para usuários, precisaríamos de um IUserApiClient. 
    // Por enquanto, como a instrução foca no CRUD de Cursos/Materias, vou usar o que temos.
    private readonly AppDbContext _db; 

    public DashboardService(ICursoApiClient cursoApi, IMateriaApiClient materiaApi, AppDbContext db)
    {
        _cursoApi = cursoApi;
        _materiaApi = materiaApi;
        _db = db;
    }

    // ---------- Cards ----------
    public async Task<int> TotalCursosAsync(CancellationToken ct = default)
    {
        var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = 1 };
        var res = await _cursoApi.SearchAsync(filter, ct);
        return res?.Total ?? 0;
    }

    public async Task<int> TotalMateriasAsync(CancellationToken ct = default)
    {
        var list = await _materiaApi.GetAllAsync(ct);
        return list?.Count() ?? 0;
    }

    public async Task<int> TotalUsuariosAsync(CancellationToken ct = default)
        => await _db.Users.AsNoTracking().CountAsync(ct);

    public async Task<Dictionary<string, int>> TotalUsuariosPorTipoAsync(CancellationToken ct = default)
    {
        // Contagem real baseada nos papéis (roles) associados aos usuários no Identity
        return await _db.Roles
                        .AsNoTracking()
                        .Select(r => new { 
                            Tipo = r.Name, 
                            Qtd = _db.UserRoles.Count(ur => ur.RoleId == r.Id) 
                        })
                        .ToDictionaryAsync(x => x.Tipo ?? "Não Definido", x => x.Qtd, ct);
    }

    // ---------- Gráficos ----------
    public async Task<List<(string Label, int Qtd)>> CursosPorMateriaAsync(CancellationToken ct = default)
    {
        var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = 1000 };
        var res = await _cursoApi.SearchAsync(filter, ct);
        var items = res?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

        return items.GroupBy(c => c.NomeMateria)
                    .Select(g => (g.Key ?? "Sem Matéria", g.Count()))
                    .OrderBy(x => x.Item1)
                    .ToList();
    }

    public async Task<List<(string Label, int Qtd)>> CursosPorTipoAsync(CancellationToken ct = default)
    {
        var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = 1000 };
        var res = await _cursoApi.SearchAsync(filter, ct);
        var items = res?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

        return items.GroupBy(c => c.NomeTipoCurso)
                    .Select(g => (g.Key ?? "Sem Tipo", g.Count()))
                    .OrderBy(x => x.Item1)
                    .ToList();
    }

    public async Task<List<(int Ano, int Qtd)>> CursosPorAnoAsync(CancellationToken ct = default)
    {
        var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = 1000 };
        var res = await _cursoApi.SearchAsync(filter, ct);
        var items = res?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

        return items.GroupBy(c => c.DataDeCriacao.Year)
                    .Select(g => (g.Key, g.Count()))
                    .OrderBy(x => x.Key)
                    .ToList();
    }

    // ---------- Tabela auxiliar ----------
    public async Task<List<UltimoCursoItem>> UltimosCursosAsync(int take = 5, CancellationToken ct = default)
    {
        var filter = new ProjetoFinal.Application.Filters.CursoFilter { PageSize = take, SortBy = "DataDeCriacao", Desc = true };
        var res = await _cursoApi.SearchAsync(filter, ct);
        var items = res?.Items ?? new List<ProjetoFinal.Application.DTOs.CursoDto>();

        return items.Select(c => new UltimoCursoItem
        {
            Id = c.Id,
            Nome = c.Nome,
            DataDeCriacao = c.DataDeCriacao,
            Materia = c.NomeMateria ?? "",
            TipoCurso = c.NomeTipoCurso ?? "",
            CargaHoraria = c.CargaHoraria
        }).ToList();
    }
}

public class UltimoCursoItem
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public DateTime DataDeCriacao { get; set; }
    public string Materia { get; set; } = "";
    public string TipoCurso { get; set; } = "";
    public int CargaHoraria { get; set; }
}
