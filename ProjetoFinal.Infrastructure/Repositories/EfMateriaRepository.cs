using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Application.Abstractions.Repositories;
using ProjetoFinal.Domain.Entities;
using ProjetoFinal.Infrastructure.Persistence;

namespace ProjetoFinal.Infrastructure.Repositories
{
    public sealed class EfMateriaRepository : IMateriaRepository
    {
        private readonly AppDbContext _ctx;

        public EfMateriaRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IReadOnlyList<Materia>> GetAllAsync(CancellationToken ct = default) =>
            await _ctx.Materias
                .AsNoTracking()
                .OrderBy(m => m.Nome)
                .ToListAsync(ct);
        public async Task<Materia?> GetByIdAsync(int id, CancellationToken ct = default) => await _ctx.Materias.FindAsync(new object?[] { id }, ct);
        public async Task AddAsync(Materia materia, CancellationToken ct = default) 
        {
            _ctx.Materias.Add(materia); 
            await _ctx.SaveChangesAsync(ct); 
        }
        public async Task UpdateAsync(Materia materia, CancellationToken ct = default) 
        { 
            _ctx.Materias.Update(materia); 
            await _ctx.SaveChangesAsync(ct); 
        }
        public async Task DeleteAsync(int id, CancellationToken ct = default) 
        { 
            var materia = await _ctx.Materias.FindAsync(new object?[] { id }, ct); if (materia is null) 
                return; _ctx.Materias.Remove(materia); 
                await _ctx.SaveChangesAsync(ct); 
        }
    }
}
