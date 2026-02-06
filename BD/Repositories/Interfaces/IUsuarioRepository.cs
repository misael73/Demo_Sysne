using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for Usuario entity with specific operations
/// </summary>
public interface IUsuarioRepository : IGenericRepository<Usuario>
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario?> GetWithCategoriasAsync(int id);
    Task<Usuario?> GetWithTareasAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}
