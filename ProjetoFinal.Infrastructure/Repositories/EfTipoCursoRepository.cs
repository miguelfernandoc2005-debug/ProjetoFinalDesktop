using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Application.Abstractions.Repositories;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Infrastructure.Persistence;

namespace ProjetoFinal.Infrastructure.Repositories
{
    public sealed class EfTipoCursoRepository : ITipoCursoRepository
    {
        private readonly AppDbContext _ctx;

        public EfTipoCursoRepository(AppDbContext ctx) => _ctx = ctx;

        // GET all
        public async Task<IReadOnlyList<TipoCurso>> GetAllAsync(CancellationToken ct = default) =>
            await _ctx.TiposCurso
                .AsNoTracking()
                .OrderBy(t => t.Nome)
                .ToListAsync(ct);

        // GET by Id
        public async Task<TipoCurso?> GetByIdAsync(int id, CancellationToken ct = default) =>
            await _ctx.TiposCurso.FindAsync(new object?[] { id }, ct);

        // POST (create)
        public async Task AddAsync(TipoCurso tipoCurso, CancellationToken ct = default)
        {
            _ctx.TiposCurso.Add(tipoCurso);
            await _ctx.SaveChangesAsync(ct);
        }

        // PUT (update)
        public async Task UpdateAsync(TipoCurso tipoCurso, CancellationToken ct = default)
        {
            _ctx.TiposCurso.Update(tipoCurso);
            await _ctx.SaveChangesAsync(ct);
        }

        // DELETE
        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var tipoCurso = await _ctx.TiposCurso.FindAsync(new object?[] { id }, ct);
            if (tipoCurso is null) return;

            _ctx.TiposCurso.Remove(tipoCurso);
            await _ctx.SaveChangesAsync(ct);
        }
    }
}
