using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for NotasTarea entity with specific operations
/// </summary>
public interface INotasTareaRepository : IGenericRepository<NotasTarea>
{
    Task<IEnumerable<NotasTarea>> GetByTareaIdAsync(int tareaId);
    Task<IEnumerable<NotasTarea>> GetByTareaIdOrderedByDateAsync(int tareaId);
}
