using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for Categoria entity with specific operations
/// </summary>
public interface ICategoriaRepository : IGenericRepository<Categoria>
{
    Task<IEnumerable<Categoria>> GetByUsuarioIdAsync(int usuarioId);
    Task<Categoria?> GetWithTareasAsync(int id);
    Task<bool> NombreExistsForUserAsync(string nombre, int usuarioId, int? excludeId = null);
}
