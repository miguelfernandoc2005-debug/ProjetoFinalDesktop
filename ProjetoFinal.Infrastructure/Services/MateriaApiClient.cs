using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Services;
using System.Net.Http.Json;

namespace ProjetoFinal.Infrastructure.Services;

public class MateriaApiClient : IMateriaApiClient
{
    private readonly HttpClient _http;

    public MateriaApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<MateriaDto>?> GetAllAsync(CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<IEnumerable<MateriaDto>>("api/materias", ct);
    }

    public async Task<MateriaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<MateriaDto>($"api/materias/{id}", ct);
    }

    public async Task<MateriaDto?> CreateAsync(MateriaCreateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/materias", dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MateriaDto>(cancellationToken: ct);
    }

    public async Task UpdateAsync(MateriaUpdateDto dto, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync($"api/materias/{dto.Id}", dto, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync($"api/materias/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
}
