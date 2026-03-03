using ProjetoFinal.Domain.Entities;

namespace ProjetoFinal.Application.Abstractions.Repositories;

public interface IMateriaRepository
{
    // GET all
    Task<IReadOnlyList<Materia>> GetAllAsync(CancellationToken ct = default);

    // GET by Id
    Task<Materia?> GetByIdAsync(int id, CancellationToken ct = default);

    // POST (create)
    Task AddAsync(Materia materia, CancellationToken ct = default);

    // PUT (update)
    Task UpdateAsync(Materia materia, CancellationToken ct = default);

    // DELETE
    Task DeleteAsync(int id, CancellationToken ct = default);
}
