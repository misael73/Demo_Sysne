using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for Tarea entity with specific operations
/// </summary>
public interface ITareaRepository : IGenericRepository<Tarea>
{
    Task<IEnumerable<Tarea>> GetByUsuarioIdAsync(int usuarioId);
    Task<IEnumerable<Tarea>> GetByCategoriaIdAsync(int categoriaId);
    Task<IEnumerable<Tarea>> GetByEstadoAsync(int usuarioId, string estado);
    Task<IEnumerable<Tarea>> GetByPrioridadAsync(int usuarioId, string prioridad);
    Task<Tarea?> GetWithChecklistItemsAsync(int id);
    Task<Tarea?> GetWithNotasAsync(int id);
    Task<Tarea?> GetWithDependenciasAsync(int id);
    Task<Tarea?> GetCompleteAsync(int id);
    Task<IEnumerable<Tarea>> GetTareasProgramadasAsync(int usuarioId, DateOnly fecha);
}
