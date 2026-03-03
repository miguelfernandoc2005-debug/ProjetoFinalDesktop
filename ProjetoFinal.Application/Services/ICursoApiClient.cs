using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Filters;

namespace ProjetoFinal.Application.Services;

public interface ICursoApiClient
{
    Task<PagedResult<CursoDto>?> SearchAsync(CursoFilter filter, CancellationToken ct = default);
    Task<CursoDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CursoDto?> CreateAsync(CursoCreateDto dto, CancellationToken ct = default);
    Task UpdateAsync(CursoUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
