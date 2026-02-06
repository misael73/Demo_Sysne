namespace BD.Repositories.Interfaces;

/// <summary>
/// Unit of Work interface for coordinating repository operations
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUsuarioRepository Usuarios { get; }
    ITareaRepository Tareas { get; }
    ICategoriaRepository Categorias { get; }
    IChecklistItemRepository ChecklistItems { get; }
    INotasTareaRepository NotasTareas { get; }
    ITareaDependenciaRepository TareaDependencias { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
