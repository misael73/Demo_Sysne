using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for NotasTarea entity
/// </summary>
public class NotasTareaRepository : GenericRepository<NotasTarea>, INotasTareaRepository
{
    public NotasTareaRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<NotasTarea>> GetByTareaIdAsync(int tareaId)
    {
        return await _dbSet
            .Where(n => n.TareaId == tareaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<NotasTarea>> GetByTareaIdOrderedByDateAsync(int tareaId)
    {
        return await _dbSet
            .Where(n => n.TareaId == tareaId)
            .OrderByDescending(n => n.FechaCreacion)
            .ToListAsync();
    }
}
