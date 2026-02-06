using BD.Data;
using BD.Models;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BD.Repositories;

/// <summary>
/// Repository implementation for Usuario entity
/// </summary>
public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(GestionTareasDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<Usuario?> GetWithCategoriasAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Categoria)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario?> GetWithTareasAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Tareas)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        return await _dbSet
            .AnyAsync(u => u.Email.ToLower() == email.ToLower() && 
                          (!excludeId.HasValue || u.Id != excludeId.Value));
    }
}
