using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for TareaDependencia entity
/// </summary>
public class TareaDependenciaRepository : GenericRepository<TareaDependencia>, ITareaDependenciaRepository
{
    public TareaDependenciaRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TareaDependencia>> GetDependenciasByTareaIdAsync(int tareaId)
    {
        return await _dbSet
            .Include(td => td.DependeDeTarea)
            .Where(td => td.TareaId == tareaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TareaDependencia>> GetDependientesByTareaIdAsync(int tareaId)
    {
        return await _dbSet
            .Include(td => td.Tarea)
            .Where(td => td.DependeDeTareaId == tareaId)
            .ToListAsync();
    }

    public async Task<bool> DependenciaExistsAsync(int tareaId, int dependeDeTareaId)
    {
        return await _dbSet
            .AnyAsync(td => td.TareaId == tareaId && td.DependeDeTareaId == dependeDeTareaId);
    }

    public async Task<bool> HasCircularDependencyAsync(int tareaId, int dependeDeTareaId)
    {
        // Check if adding this dependency would create a circular reference
        var visited = new HashSet<int> { tareaId };
        var queue = new Queue<int>();
        queue.Enqueue(dependeDeTareaId);

        while (queue.Count > 0)
        {
            var currentId = queue.Dequeue();
            
            if (currentId == tareaId)
                return true;

            if (visited.Contains(currentId))
                continue;

            visited.Add(currentId);

            var dependencias = await _dbSet
                .Where(td => td.TareaId == currentId)
                .Select(td => td.DependeDeTareaId)
                .ToListAsync();

            foreach (var depId in dependencias)
            {
                queue.Enqueue(depId);
            }
        }

        return false;
    }

    public async Task<bool> AllDependenciasCompletadasAsync(int tareaId)
    {
        var dependencias = await _dbSet
            .Include(td => td.DependeDeTarea)
            .Where(td => td.TareaId == tareaId)
            .ToListAsync();

        return dependencias.All(td => td.DependeDeTarea.Estado == "completada");
    }
}
