using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Services;
using System.Net.Http.Json;

namespace ProjetoFinal.Infrastructure.Services;

public class TipoDeCursosApiClient : ITipoDeCursosApiClient
{
    private readonly HttpClient _http;

    public TipoDeCursosApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<TipoCursoDto>?> GetAllAsync(CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<IEnumerable<TipoCursoDto>>("api/tipodecursos", ct);
    }

    public async Task<TipoCursoDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<TipoCursoDto>($"api/tipodecursos/{id}", ct);
    }

    public async Task<TipoCursoDto?> CreateAsync(TipoCursoCreateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/tipodecursos", dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TipoCursoDto>(cancellationToken: ct);
    }

    public async Task UpdateAsync(TipoCursoUpdateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync($"api/tipodecursos/{dto.Id}", dto, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync($"api/tipodecursos/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
}
