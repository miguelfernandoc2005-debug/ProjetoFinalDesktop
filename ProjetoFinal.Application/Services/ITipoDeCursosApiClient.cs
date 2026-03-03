using ProjetoFinal.Application.DTOs;

namespace ProjetoFinal.Application.Services;

public interface ITipoDeCursosApiClient
{
    Task<IEnumerable<TipoCursoDto>?> GetAllAsync(CancellationToken ct = default);
    Task<TipoCursoDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TipoCursoDto?> CreateAsync(TipoCursoCreateDto dto, CancellationToken ct = default);
    Task UpdateAsync(TipoCursoUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
