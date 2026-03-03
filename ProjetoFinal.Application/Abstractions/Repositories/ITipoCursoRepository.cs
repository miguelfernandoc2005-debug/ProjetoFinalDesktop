using ProjetoFinal.Domain.Entities;

namespace ProjetoFinal.Application.Abstractions.Repositories;

// Repositório para operações relacionadas a TipoCurso
public interface ITipoCursoRepository
{
    // GET all
    Task<IReadOnlyList<TipoCurso>> GetAllAsync(CancellationToken ct = default);

    // GET by Id
    Task<TipoCurso?> GetByIdAsync(int id, CancellationToken ct = default);

    // POST (create)
    Task AddAsync(TipoCurso tipoCurso, CancellationToken ct = default);

    // PUT (update)
    Task UpdateAsync(TipoCurso tipoCurso, CancellationToken ct = default);

    // DELETE
    Task DeleteAsync(int id, CancellationToken ct = default);
}
