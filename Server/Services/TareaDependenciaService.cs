using BD.Models;
using BD.Repositories.Interfaces;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for TareaDependencia operations
/// </summary>
public class TareaDependenciaService : ITareaDependenciaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TareaDependenciaService> _logger;

    public TareaDependenciaService(IUnitOfWork unitOfWork, ILogger<TareaDependenciaService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<TareaDependenciaDto>> GetByIdAsync(int id)
    {
        try
        {
            var dependencia = await _unitOfWork.TareaDependencias.GetByIdAsync(id);
            
            if (dependencia == null)
                return new ApiResponse<TareaDependenciaDto>(false, "Dependencia no encontrada", null);

            return new ApiResponse<TareaDependenciaDto>(true, "Dependencia encontrada", MapToDto(dependencia));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dependencia {Id}", id);
            return new ApiResponse<TareaDependenciaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDependenciaDto>>> GetDependenciasByTareaIdAsync(int tareaId)
    {
        try
        {
            var dependencias = await _unitOfWork.TareaDependencias.GetDependenciasByTareaIdAsync(tareaId);
            var dtos = dependencias.Select(MapToDto).ToList();
            
            return new ApiResponse<List<TareaDependenciaDto>>(true, "Dependencias obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dependencias de la tarea {TareaId}", tareaId);
            return new ApiResponse<List<TareaDependenciaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDependenciaDto>>> GetDependientesByTareaIdAsync(int tareaId)
    {
        try
        {
            var dependientes = await _unitOfWork.TareaDependencias.GetDependientesByTareaIdAsync(tareaId);
            var dtos = dependientes.Select(d => new TareaDependenciaDto(
                d.Id,
                d.TareaId,
                d.DependeDeTareaId,
                d.Tarea?.Titulo,
                d.Tarea?.Estado,
                d.FechaCreacion
            )).ToList();
            
            return new ApiResponse<List<TareaDependenciaDto>>(true, "Dependientes obtenidos", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dependientes de la tarea {TareaId}", tareaId);
            return new ApiResponse<List<TareaDependenciaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<TareaDependenciaDto>> CreateAsync(TareaDependenciaCreateDto dto)
    {
        try
        {
            // Validate tasks exist
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(dto.TareaId);
            if (tarea == null)
                return new ApiResponse<TareaDependenciaDto>(false, "Tarea no encontrada", null);

            var tareaDependencia = await _unitOfWork.Tareas.GetByIdAsync(dto.DependeDeTareaId);
            if (tareaDependencia == null)
                return new ApiResponse<TareaDependenciaDto>(false, "Tarea de dependencia no encontrada", null);

            // Validate same user
            if (tarea.UsuarioId != tareaDependencia.UsuarioId)
                return new ApiResponse<TareaDependenciaDto>(false, "Las tareas deben pertenecer al mismo usuario", null);

            // Check for self-dependency
            if (dto.TareaId == dto.DependeDeTareaId)
                return new ApiResponse<TareaDependenciaDto>(false, "Una tarea no puede depender de sí misma", null);

            // Check for existing dependency
            if (await _unitOfWork.TareaDependencias.DependenciaExistsAsync(dto.TareaId, dto.DependeDeTareaId))
                return new ApiResponse<TareaDependenciaDto>(false, "Esta dependencia ya existe", null);

            // Check for circular dependency
            if (await _unitOfWork.TareaDependencias.HasCircularDependencyAsync(dto.TareaId, dto.DependeDeTareaId))
                return new ApiResponse<TareaDependenciaDto>(false, "Esta dependencia crearía una referencia circular", null);

            var dependencia = new TareaDependencia
            {
                TareaId = dto.TareaId,
                DependeDeTareaId = dto.DependeDeTareaId,
                FechaCreacion = DateTime.UtcNow
            };

            await _unitOfWork.TareaDependencias.AddAsync(dependencia);

            // Update task status to blocked if dependency is not completed
            if (tareaDependencia.Estado != "completada")
            {
                tarea.Estado = "bloqueada";
                _unitOfWork.Tareas.Update(tarea);
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Dependencia creada: Tarea {TareaId} depende de {DependeDeTareaId}", 
                dto.TareaId, dto.DependeDeTareaId);
            
            return new ApiResponse<TareaDependenciaDto>(true, "Dependencia creada exitosamente", MapToDto(dependencia));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear dependencia");
            return new ApiResponse<TareaDependenciaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var dependencia = await _unitOfWork.TareaDependencias.GetByIdAsync(id);
            
            if (dependencia == null)
                return new ApiResponse<bool>(false, "Dependencia no encontrada", false);

            var tareaId = dependencia.TareaId;

            _unitOfWork.TareaDependencias.Remove(dependencia);
            await _unitOfWork.SaveChangesAsync();

            // Check if task can be unblocked
            await UpdateTareaBlockedStatusAsync(tareaId);

            _logger.LogInformation("Dependencia eliminada: {Id}", id);
            
            return new ApiResponse<bool>(true, "Dependencia eliminada", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar dependencia {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    public async Task<ApiResponse<bool>> CanStartTareaAsync(int tareaId)
    {
        try
        {
            var allCompleted = await _unitOfWork.TareaDependencias.AllDependenciasCompletadasAsync(tareaId);
            
            return new ApiResponse<bool>(true, 
                allCompleted ? "La tarea puede iniciarse" : "La tarea tiene dependencias sin completar", 
                allCompleted);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar dependencias de la tarea {TareaId}", tareaId);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    private async Task UpdateTareaBlockedStatusAsync(int tareaId)
    {
        var tarea = await _unitOfWork.Tareas.GetByIdAsync(tareaId);
        if (tarea != null && tarea.Estado == "bloqueada")
        {
            var allCompleted = await _unitOfWork.TareaDependencias.AllDependenciasCompletadasAsync(tareaId);
            if (allCompleted)
            {
                tarea.Estado = "pendiente";
                tarea.FechaActualizacion = DateTime.UtcNow;
                _unitOfWork.Tareas.Update(tarea);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }

    private static TareaDependenciaDto MapToDto(TareaDependencia dep)
    {
        return new TareaDependenciaDto(
            dep.Id,
            dep.TareaId,
            dep.DependeDeTareaId,
            dep.DependeDeTarea?.Titulo,
            dep.DependeDeTarea?.Estado,
            dep.FechaCreacion
        );
    }
}
