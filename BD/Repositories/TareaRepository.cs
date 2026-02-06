using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for Tarea entity
/// </summary>
public class TareaRepository : GenericRepository<Tarea>, ITareaRepository
{
    public TareaRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Tarea>> GetByUsuarioIdAsync(int usuarioId)
    {
        return await _dbSet
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarea>> GetByCategoriaIdAsync(int categoriaId)
    {
        return await _dbSet
            .Where(t => t.CategoriaId == categoriaId)
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarea>> GetByEstadoAsync(int usuarioId, string estado)
    {
        return await _dbSet
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId && t.Estado == estado)
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarea>> GetByPrioridadAsync(int usuarioId, string prioridad)
    {
        return await _dbSet
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId && t.Prioridad == prioridad)
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<Tarea?> GetWithChecklistItemsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.ChecklistItems.OrderBy(c => c.Orden))
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tarea?> GetWithNotasAsync(int id)
    {
        return await _dbSet
            .Include(t => t.NotasTareas.OrderByDescending(n => n.FechaCreacion))
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tarea?> GetWithDependenciasAsync(int id)
    {
        return await _dbSet
            .Include(t => t.TareaDependenciaTareas)
                .ThenInclude(td => td.DependeDeTarea)
            .Include(t => t.TareaDependenciaDependeDeTareas)
                .ThenInclude(td => td.Tarea)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tarea?> GetCompleteAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Categoria)
            .Include(t => t.ChecklistItems.OrderBy(c => c.Orden))
            .Include(t => t.NotasTareas.OrderByDescending(n => n.FechaCreacion))
            .Include(t => t.TareaDependenciaTareas)
                .ThenInclude(td => td.DependeDeTarea)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Tarea>> GetTareasProgramadasAsync(int usuarioId, DateOnly fecha)
    {
        return await _dbSet
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId && 
                       t.TipoTarea == "programada" &&
                       t.FechaInicio <= fecha &&
                       (t.FechaFin == null || t.FechaFin >= fecha))
            .OrderBy(t => t.HoraInicio)
            .ToListAsync();
    }
}
