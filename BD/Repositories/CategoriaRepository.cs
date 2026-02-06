using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for Categoria entity
/// </summary>
public class CategoriaRepository : GenericRepository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Categoria>> GetByUsuarioIdAsync(int usuarioId)
    {
        return await _dbSet
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<Categoria?> GetWithTareasAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Tareas)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> NombreExistsForUserAsync(string nombre, int usuarioId, int? excludeId = null)
    {
        return await _dbSet
            .AnyAsync(c => c.UsuarioId == usuarioId && 
                          c.Nombre.ToLower() == nombre.ToLower() &&
                          (!excludeId.HasValue || c.Id != excludeId.Value));
    }
}
