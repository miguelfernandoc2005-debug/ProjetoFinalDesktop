using ProjetoFinal.Application.DTOs;

namespace ProjetoFinal.Application.Services;

public interface IMateriaApiClient
{
    Task<IEnumerable<MateriaDto>?> GetAllAsync(CancellationToken ct = default);
    Task<MateriaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MateriaDto?> CreateAsync(MateriaCreateDto dto, CancellationToken ct = default);
    Task UpdateAsync(MateriaUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
