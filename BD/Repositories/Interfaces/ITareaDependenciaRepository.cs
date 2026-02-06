using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for TareaDependencia entity with specific operations
/// </summary>
public interface ITareaDependenciaRepository : IGenericRepository<TareaDependencia>
{
    Task<IEnumerable<TareaDependencia>> GetDependenciasByTareaIdAsync(int tareaId);
    Task<IEnumerable<TareaDependencia>> GetDependientesByTareaIdAsync(int tareaId);
    Task<bool> DependenciaExistsAsync(int tareaId, int dependeDeTareaId);
    Task<bool> HasCircularDependencyAsync(int tareaId, int dependeDeTareaId);
    Task<bool> AllDependenciasCompletadasAsync(int tareaId);
}
