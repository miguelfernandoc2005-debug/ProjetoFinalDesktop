using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Filters;
using ProjetoFinal.Application.Services;
using System.Net.Http.Json;
using System.Text;

namespace ProjetoFinal.Infrastructure.Services;

public class CursoApiClient : ICursoApiClient
{
    private readonly HttpClient _http;

    public CursoApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<PagedResult<CursoDto>?> SearchAsync(CursoFilter filter, CancellationToken ct = default)
    {
        var query = new StringBuilder("api/cursos?");

        if (filter.IdMateria.HasValue)
            query.Append($"IdMateria={filter.IdMateria.Value}&");

        if (filter.IdTipoCurso.HasValue)
            query.Append($"IdTipoCurso={filter.IdTipoCurso.Value}&");

        if (!string.IsNullOrWhiteSpace(filter.Q))
            query.Append($"Q={Uri.EscapeDataString(filter.Q)}&");

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
            query.Append($"SortBy={filter.SortBy}&");

        query.Append($"Desc={filter.Desc}&");
        query.Append($"Page={filter.Page}&PageSize={filter.PageSize}");

        return await _http.GetFromJsonAsync<PagedResult<CursoDto>>(query.ToString(), ct);
    }

    public async Task<CursoDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<CursoDto>($"api/cursos/{id}", ct);
    }

    public async Task<CursoDto?> CreateAsync(CursoCreateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/cursos", dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CursoDto>(cancellationToken: ct);
    }

    public async Task UpdateAsync(CursoUpdateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync($"api/cursos/{dto.Id}", dto, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync($"api/cursos/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
}
