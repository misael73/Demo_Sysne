using BD.Models;

namespace BD.Repositories.Interfaces;

/// <summary>
/// Repository interface for ChecklistItem entity with specific operations
/// </summary>
public interface IChecklistItemRepository : IGenericRepository<ChecklistItem>
{
    Task<IEnumerable<ChecklistItem>> GetByTareaIdAsync(int tareaId);
    Task<IEnumerable<ChecklistItem>> GetByTareaIdOrderedAsync(int tareaId);
    Task<int> GetMaxOrdenAsync(int tareaId);
    Task<decimal> CalcularPorcentajeCompletadoAsync(int tareaId);
}
