using BD.Data;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace BD.Repositories;

/// <summary>
/// Unit of Work implementation for coordinating repository operations
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly GestionTareasDbContext _context;
    private IDbContextTransaction? _transaction;
    
    private IUsuarioRepository? _usuarios;
    private ITareaRepository? _tareas;
    private ICategoriaRepository? _categorias;
    private IChecklistItemRepository? _checklistItems;
    private INotasTareaRepository? _notasTareas;
    private ITareaDependenciaRepository? _tareaDependencias;

    public UnitOfWork(GestionTareasDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IUsuarioRepository Usuarios => 
        _usuarios ??= new UsuarioRepository(_context);

    public ITareaRepository Tareas => 
        _tareas ??= new TareaRepository(_context);

    public ICategoriaRepository Categorias => 
        _categorias ??= new CategoriaRepository(_context);

    public IChecklistItemRepository ChecklistItems => 
        _checklistItems ??= new ChecklistItemRepository(_context);

    public INotasTareaRepository NotasTareas => 
        _notasTareas ??= new NotasTareaRepository(_context);

    public ITareaDependenciaRepository TareaDependencias => 
        _tareaDependencias ??= new TareaDependenciaRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
