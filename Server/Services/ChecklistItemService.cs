using BD.Models;
using BD.Repositories.Interfaces;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for ChecklistItem operations
/// </summary>
public class ChecklistItemService : IChecklistItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ChecklistItemService> _logger;

    public ChecklistItemService(IUnitOfWork unitOfWork, ILogger<ChecklistItemService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<ChecklistItemDto>> GetByIdAsync(int id)
    {
        try
        {
            var item = await _unitOfWork.ChecklistItems.GetByIdAsync(id);
            
            if (item == null)
                return new ApiResponse<ChecklistItemDto>(false, "Item de checklist no encontrado", null);

            return new ApiResponse<ChecklistItemDto>(true, "Item encontrado", MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener item de checklist {Id}", id);
            return new ApiResponse<ChecklistItemDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<ChecklistItemDto>>> GetByTareaIdAsync(int tareaId)
    {
        try
        {
            var items = await _unitOfWork.ChecklistItems.GetByTareaIdOrderedAsync(tareaId);
            var dtos = items.Select(MapToDto).ToList();
            
            return new ApiResponse<List<ChecklistItemDto>>(true, "Items obtenidos", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener items de la tarea {TareaId}", tareaId);
            return new ApiResponse<List<ChecklistItemDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<ChecklistItemDto>> CreateAsync(ChecklistItemCreateDto dto)
    {
        try
        {
            // Validate task exists
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(dto.TareaId);
            if (tarea == null)
                return new ApiResponse<ChecklistItemDto>(false, "Tarea no encontrada", null);

            // Get max orden if not provided
            var orden = dto.Orden ?? (await _unitOfWork.ChecklistItems.GetMaxOrdenAsync(dto.TareaId) + 1);

            var item = new ChecklistItem
            {
                TareaId = dto.TareaId,
                Descripcion = dto.Descripcion,
                Orden = orden,
                Completado = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _unitOfWork.ChecklistItems.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            // Update task progress
            await UpdateTareaProgressAsync(dto.TareaId);

            _logger.LogInformation("Item de checklist creado: {Id}", item.Id);
            
            return new ApiResponse<ChecklistItemDto>(true, "Item creado exitosamente", MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear item de checklist");
            return new ApiResponse<ChecklistItemDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<ChecklistItemDto>> UpdateAsync(int id, ChecklistItemUpdateDto dto)
    {
        try
        {
            var item = await _unitOfWork.ChecklistItems.GetByIdAsync(id);
            
            if (item == null)
                return new ApiResponse<ChecklistItemDto>(false, "Item no encontrado", null);

            if (!string.IsNullOrEmpty(dto.Descripcion))
                item.Descripcion = dto.Descripcion;

            if (dto.Completado.HasValue)
            {
                item.Completado = dto.Completado;
                item.FechaCompletado = dto.Completado.Value ? DateTime.UtcNow : null;
            }

            if (dto.Orden.HasValue)
                item.Orden = dto.Orden;

            _unitOfWork.ChecklistItems.Update(item);
            await _unitOfWork.SaveChangesAsync();

            // Update task progress
            await UpdateTareaProgressAsync(item.TareaId);

            return new ApiResponse<ChecklistItemDto>(true, "Item actualizado", MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar item de checklist {Id}", id);
            return new ApiResponse<ChecklistItemDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var item = await _unitOfWork.ChecklistItems.GetByIdAsync(id);
            
            if (item == null)
                return new ApiResponse<bool>(false, "Item no encontrado", false);

            var tareaId = item.TareaId;

            _unitOfWork.ChecklistItems.Remove(item);
            await _unitOfWork.SaveChangesAsync();

            // Update task progress
            await UpdateTareaProgressAsync(tareaId);

            _logger.LogInformation("Item de checklist eliminado: {Id}", id);
            
            return new ApiResponse<bool>(true, "Item eliminado", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar item de checklist {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    public async Task<ApiResponse<ChecklistItemDto>> ToggleCompletadoAsync(int id)
    {
        try
        {
            var item = await _unitOfWork.ChecklistItems.GetByIdAsync(id);
            
            if (item == null)
                return new ApiResponse<ChecklistItemDto>(false, "Item no encontrado", null);

            item.Completado = !(item.Completado ?? false);
            item.FechaCompletado = item.Completado == true ? DateTime.UtcNow : null;

            _unitOfWork.ChecklistItems.Update(item);
            await _unitOfWork.SaveChangesAsync();

            // Update task progress
            await UpdateTareaProgressAsync(item.TareaId);

            return new ApiResponse<ChecklistItemDto>(true, "Estado cambiado", MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cambiar estado del item {Id}", id);
            return new ApiResponse<ChecklistItemDto>(false, "Error interno del servidor", null);
        }
    }

    private async Task UpdateTareaProgressAsync(int tareaId)
    {
        var tarea = await _unitOfWork.Tareas.GetByIdAsync(tareaId);
        if (tarea != null && tarea.TipoTarea == "checklist")
        {
            var porcentaje = await _unitOfWork.ChecklistItems.CalcularPorcentajeCompletadoAsync(tareaId);
            var estadoAnterior = tarea.Estado;
            tarea.PorcentajeAvance = porcentaje;
            tarea.FechaActualizacion = DateTime.UtcNow;
            
            // Auto-change to "en_progreso" when progress is between 0 and 100%
            if (porcentaje > 0 && porcentaje < 100)
            {
                if (tarea.Estado == "pendiente")
                {
                    tarea.Estado = "en_progreso";
                    _logger.LogInformation("Tarea {TareaId} cambió automáticamente a en_progreso (avance: {Porcentaje}%)", tareaId, porcentaje);
                }
            }
            // Auto-change to "completada" when 100%
            else if (porcentaje >= 100)
            {
                tarea.Estado = "completada";
                tarea.FechaCompletada = DateTime.UtcNow;
                _logger.LogInformation("Tarea {TareaId} completada automáticamente (100%)", tareaId);
            }
            // Reset to "pendiente" if all items were unchecked
            else if (porcentaje == 0 && tarea.Estado == "en_progreso")
            {
                tarea.Estado = "pendiente";
                _logger.LogInformation("Tarea {TareaId} volvió a pendiente (avance: 0%)", tareaId);
            }
            
            _unitOfWork.Tareas.Update(tarea);
            await _unitOfWork.SaveChangesAsync();
            
            // Auto-unblock dependent tasks when this task is completed
            if (tarea.Estado == "completada" && estadoAnterior != "completada")
            {
                await UnblockDependentTasksAsync(tareaId);
            }
        }
    }
    
    /// <summary>
    /// Unblock tasks that depend on the completed task if all their dependencies are now completed
    /// </summary>
    private async Task UnblockDependentTasksAsync(int completedTareaId)
    {
        try
        {
            // Get all tasks that depend on this completed task
            var dependientes = await _unitOfWork.TareaDependencias.GetDependientesByTareaIdAsync(completedTareaId);
            
            foreach (var dep in dependientes)
            {
                var tareaDepende = await _unitOfWork.Tareas.GetByIdAsync(dep.TareaId);
                if (tareaDepende != null && tareaDepende.Estado == "bloqueada")
                {
                    // Check if all dependencies of this task are now completed
                    var allDepsCompleted = await _unitOfWork.TareaDependencias.AllDependenciasCompletadasAsync(dep.TareaId);
                    if (allDepsCompleted)
                    {
                        tareaDepende.Estado = "pendiente";
                        tareaDepende.FechaActualizacion = DateTime.UtcNow;
                        _unitOfWork.Tareas.Update(tareaDepende);
                        _logger.LogInformation("Tarea {TareaId} desbloqueada automáticamente tras completar tarea {CompletadaId}", dep.TareaId, completedTareaId);
                    }
                }
            }
            
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desbloquear tareas dependientes de {TareaId}", completedTareaId);
        }
    }

    private static ChecklistItemDto MapToDto(ChecklistItem item)
    {
        return new ChecklistItemDto(
            item.Id,
            item.TareaId,
            item.Descripcion,
            item.Completado,
            item.Orden,
            item.FechaCompletado,
            item.FechaCreacion
        );
    }
}
