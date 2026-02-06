using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for ChecklistItem entity
/// </summary>
public class ChecklistItemRepository : GenericRepository<ChecklistItem>, IChecklistItemRepository
{
    public ChecklistItemRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ChecklistItem>> GetByTareaIdAsync(int tareaId)
    {
        return await _dbSet
            .Where(c => c.TareaId == tareaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<ChecklistItem>> GetByTareaIdOrderedAsync(int tareaId)
    {
        return await _dbSet
            .Where(c => c.TareaId == tareaId)
            .OrderBy(c => c.Orden)
            .ToListAsync();
    }

    public async Task<int> GetMaxOrdenAsync(int tareaId)
    {
        var maxOrden = await _dbSet
            .Where(c => c.TareaId == tareaId)
            .MaxAsync(c => (int?)c.Orden);
        
        return maxOrden ?? 0;
    }

    public async Task<decimal> CalcularPorcentajeCompletadoAsync(int tareaId)
    {
        var items = await _dbSet
            .Where(c => c.TareaId == tareaId)
            .ToListAsync();

        if (items.Count == 0)
            return 0;

        var completados = items.Count(c => c.Completado == true);
        return Math.Round((decimal)completados / items.Count * 100, 2);
    }
}
