using BD.Models;
using BD.Repositories.Interfaces;
using Server.Constants;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for Tarea operations
/// </summary>
public class TareaService : ITareaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TareaService> _logger;

    public TareaService(IUnitOfWork unitOfWork, ILogger<TareaService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<TareaDto>> GetByIdAsync(int id)
    {
        try
        {
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(id);
            
            if (tarea == null)
                return new ApiResponse<TareaDto>(false, "Tarea no encontrada", null);

            return new ApiResponse<TareaDto>(true, "Tarea encontrada", MapToDto(tarea));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tarea {Id}", id);
            return new ApiResponse<TareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDto>>> GetByUsuarioIdAsync(int usuarioId)
    {
        try
        {
            var tareas = await _unitOfWork.Tareas.GetByUsuarioIdAsync(usuarioId);
            var dtos = tareas.Select(MapToDto).ToList();
            
            return new ApiResponse<List<TareaDto>>(true, "Tareas obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tareas del usuario {UsuarioId}", usuarioId);
            return new ApiResponse<List<TareaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDto>>> GetByEstadoAsync(int usuarioId, string estado)
    {
        try
        {
            if (!TareaConstants.ValidEstados.Contains(estado.ToLower()))
                return new ApiResponse<List<TareaDto>>(false, $"Estado inválido. Valores permitidos: {string.Join(", ", TareaConstants.ValidEstados)}", null);

            var tareas = await _unitOfWork.Tareas.GetByEstadoAsync(usuarioId, estado.ToLower());
            var dtos = tareas.Select(MapToDto).ToList();
            
            return new ApiResponse<List<TareaDto>>(true, "Tareas obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tareas por estado {Estado} del usuario {UsuarioId}", estado, usuarioId);
            return new ApiResponse<List<TareaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDto>>> GetByPrioridadAsync(int usuarioId, string prioridad)
    {
        try
        {
            if (!TareaConstants.ValidPrioridades.Contains(prioridad.ToLower()))
                return new ApiResponse<List<TareaDto>>(false, $"Prioridad inválida. Valores permitidos: {string.Join(", ", TareaConstants.ValidPrioridades)}", null);

            var tareas = await _unitOfWork.Tareas.GetByPrioridadAsync(usuarioId, prioridad.ToLower());
            var dtos = tareas.Select(MapToDto).ToList();
            
            return new ApiResponse<List<TareaDto>>(true, "Tareas obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tareas por prioridad {Prioridad} del usuario {UsuarioId}", prioridad, usuarioId);
            return new ApiResponse<List<TareaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<TareaDto>>> GetByCategoriaIdAsync(int categoriaId)
    {
        try
        {
            var tareas = await _unitOfWork.Tareas.GetByCategoriaIdAsync(categoriaId);
            var dtos = tareas.Select(MapToDto).ToList();
            
            return new ApiResponse<List<TareaDto>>(true, "Tareas obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tareas de la categoría {CategoriaId}", categoriaId);
            return new ApiResponse<List<TareaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<TareaCompleteDto>> GetCompleteAsync(int id)
    {
        try
        {
            var tarea = await _unitOfWork.Tareas.GetCompleteAsync(id);
            
            if (tarea == null)
                return new ApiResponse<TareaCompleteDto>(false, "Tarea no encontrada", null);

            // Get dependency info (tasks that this task depends on)
            var dependencias = tarea.TareaDependenciaTareas.ToList();
            var dependenciasInfo = new List<DependenciaInfoDto>();
            bool esBloqueada = false;
            
            foreach (var dep in dependencias)
            {
                var tareaDependeDe = await _unitOfWork.Tareas.GetByIdAsync(dep.DependeDeTareaId);
                if (tareaDependeDe != null)
                {
                    var completada = tareaDependeDe.Estado?.ToLower() == "completada";
                    dependenciasInfo.Add(new DependenciaInfoDto(
                        tareaDependeDe.Id,
                        tareaDependeDe.Titulo,
                        tareaDependeDe.Estado ?? "pendiente",
                        completada
                    ));
                    
                    if (!completada)
                        esBloqueada = true;
                }
            }

            var dto = new TareaCompleteDto(
                MapToDto(tarea),
                tarea.ChecklistItems.Select(MapChecklistItemToDto).ToList(),
                tarea.NotasTareas.Select(MapNotaToDto).ToList(),
                dependencias.Select(MapDependenciaToDto).ToList(),
                esBloqueada,
                dependenciasInfo
            );

            return new ApiResponse<TareaCompleteDto>(true, "Tarea completa encontrada", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tarea completa {Id}", id);
            return new ApiResponse<TareaCompleteDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<TareaDto>> CreateAsync(TareaCreateDto dto)
    {
        try
        {
            // Validate user exists
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(dto.UsuarioId);
            if (usuario == null)
                return new ApiResponse<TareaDto>(false, "Usuario no encontrado", null);

            // Validate category if provided
            if (dto.CategoriaId.HasValue)
            {
                var categoria = await _unitOfWork.Categorias.GetByIdAsync(dto.CategoriaId.Value);
                if (categoria == null || categoria.UsuarioId != dto.UsuarioId)
                    return new ApiResponse<TareaDto>(false, "Categoría no válida", null);
            }

            // Validate tipo_tarea
            var tipoTarea = dto.TipoTarea?.ToLower() ?? "normal";
            if (!TareaConstants.ValidTiposTarea.Contains(tipoTarea))
                return new ApiResponse<TareaDto>(false, $"Tipo de tarea inválido. Valores permitidos: {string.Join(", ", TareaConstants.ValidTiposTarea)}", null);

            // Validate prioridad
            var prioridad = dto.Prioridad?.ToLower() ?? "media";
            if (!TareaConstants.ValidPrioridades.Contains(prioridad))
                return new ApiResponse<TareaDto>(false, $"Prioridad inválida. Valores permitidos: {string.Join(", ", TareaConstants.ValidPrioridades)}", null);

            var tarea = new Tarea
            {
                UsuarioId = dto.UsuarioId,
                CategoriaId = dto.CategoriaId,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                TipoTarea = tipoTarea,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                TiempoEstimadoMinutos = dto.TiempoEstimadoMinutos,
                DiasSemana = dto.DiasSemana,
                Prioridad = prioridad,
                Estado = "pendiente",
                PorcentajeAvance = 0,
                FechaCreacion = DateTime.UtcNow
            };

            await _unitOfWork.Tareas.AddAsync(tarea);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Tarea creada: {Id} - {Titulo}", tarea.Id, tarea.Titulo);
            
            return new ApiResponse<TareaDto>(true, "Tarea creada exitosamente", MapToDto(tarea));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear tarea");
            return new ApiResponse<TareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<TareaDto>> UpdateAsync(int id, TareaUpdateDto dto)
    {
        try
        {
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(id);
            
            if (tarea == null)
                return new ApiResponse<TareaDto>(false, "Tarea no encontrada", null);

            // Update fields if provided
            if (dto.CategoriaId.HasValue)
            {
                var categoria = await _unitOfWork.Categorias.GetByIdAsync(dto.CategoriaId.Value);
                if (categoria == null || categoria.UsuarioId != tarea.UsuarioId)
                    return new ApiResponse<TareaDto>(false, "Categoría no válida", null);
                tarea.CategoriaId = dto.CategoriaId;
            }

            if (!string.IsNullOrEmpty(dto.Titulo))
                tarea.Titulo = dto.Titulo;
            
            if (dto.Descripcion != null)
                tarea.Descripcion = dto.Descripcion;
            
            if (!string.IsNullOrEmpty(dto.TipoTarea))
            {
                if (!TareaConstants.ValidTiposTarea.Contains(dto.TipoTarea.ToLower()))
                    return new ApiResponse<TareaDto>(false, "Tipo de tarea inválido", null);
                tarea.TipoTarea = dto.TipoTarea.ToLower();
            }
            
            if (dto.FechaInicio.HasValue)
                tarea.FechaInicio = dto.FechaInicio;
            
            if (dto.FechaFin.HasValue)
                tarea.FechaFin = dto.FechaFin;
            
            if (dto.HoraInicio.HasValue)
                tarea.HoraInicio = dto.HoraInicio;
            
            if (dto.HoraFin.HasValue)
                tarea.HoraFin = dto.HoraFin;
            
            if (dto.TiempoEstimadoMinutos.HasValue)
                tarea.TiempoEstimadoMinutos = dto.TiempoEstimadoMinutos;
            
            if (dto.DiasSemana != null)
                tarea.DiasSemana = dto.DiasSemana;
            
            if (!string.IsNullOrEmpty(dto.Prioridad))
            {
                if (!TareaConstants.ValidPrioridades.Contains(dto.Prioridad.ToLower()))
                    return new ApiResponse<TareaDto>(false, "Prioridad inválida", null);
                tarea.Prioridad = dto.Prioridad.ToLower();
            }
            
            if (!string.IsNullOrEmpty(dto.Estado))
            {
                var cambioEstado = await CambiarEstadoInternalAsync(tarea, dto.Estado.ToLower());
                if (!cambioEstado.Success)
                    return new ApiResponse<TareaDto>(false, cambioEstado.Message, null);
            }

            tarea.FechaActualizacion = DateTime.UtcNow;
            _unitOfWork.Tareas.Update(tarea);
            await _unitOfWork.SaveChangesAsync();

            return new ApiResponse<TareaDto>(true, "Tarea actualizada", MapToDto(tarea));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar tarea {Id}", id);
            return new ApiResponse<TareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(id);
            
            if (tarea == null)
                return new ApiResponse<bool>(false, "Tarea no encontrada", false);

            // Delete dependencies where this task is the dependent (tarea_id)
            var dependenciasComoDependiente = await _unitOfWork.TareaDependencias.GetDependenciasByTareaIdAsync(id);
            foreach (var dep in dependenciasComoDependiente)
            {
                _unitOfWork.TareaDependencias.Remove(dep);
            }

            // Delete dependencies where other tasks depend on this task (depende_de_tarea_id)
            var dependenciasComoRequisito = await _unitOfWork.TareaDependencias.GetDependientesByTareaIdAsync(id);
            foreach (var dep in dependenciasComoRequisito)
            {
                _unitOfWork.TareaDependencias.Remove(dep);
            }

            _unitOfWork.Tareas.Remove(tarea);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Tarea eliminada: {Id}", id);
            
            return new ApiResponse<bool>(true, "Tarea eliminada", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar tarea {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    public async Task<ApiResponse<TareaDto>> CambiarEstadoAsync(int id, string nuevoEstado)
    {
        try
        {
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(id);
            
            if (tarea == null)
                return new ApiResponse<TareaDto>(false, "Tarea no encontrada", null);

            var resultado = await CambiarEstadoInternalAsync(tarea, nuevoEstado.ToLower());
            if (!resultado.Success)
                return new ApiResponse<TareaDto>(false, resultado.Message, null);

            tarea.FechaActualizacion = DateTime.UtcNow;
            _unitOfWork.Tareas.Update(tarea);
            await _unitOfWork.SaveChangesAsync();

            // Auto-unblock dependent tasks when this task is completed
            if (nuevoEstado.Equals("completada", StringComparison.OrdinalIgnoreCase))
            {
                await UnblockDependentTasksAsync(id);
            }

            return new ApiResponse<TareaDto>(true, "Estado cambiado", MapToDto(tarea));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cambiar estado de tarea {Id}", id);
            return new ApiResponse<TareaDto>(false, "Error interno del servidor", null);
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
                        _logger.LogInformation("Tarea {TareaId} desbloqueada automáticamente", dep.TareaId);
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

    private async Task<ApiResponse<bool>> CambiarEstadoInternalAsync(Tarea tarea, string nuevoEstado)
    {
        if (!TareaConstants.ValidEstados.Contains(nuevoEstado))
            return new ApiResponse<bool>(false, $"Estado inválido. Valores permitidos: {string.Join(", ", TareaConstants.ValidEstados)}", false);

        // Check dependencies for starting a task
        if (nuevoEstado == "en_progreso" && tarea.Estado == "bloqueada")
        {
            var dependenciasCompletadas = await _unitOfWork.TareaDependencias.AllDependenciasCompletadasAsync(tarea.Id);
            if (!dependenciasCompletadas)
                return new ApiResponse<bool>(false, "No se puede iniciar la tarea porque tiene dependencias sin completar", false);
        }

        tarea.Estado = nuevoEstado;

        if (nuevoEstado == "completada")
        {
            tarea.FechaCompletada = DateTime.UtcNow;
            tarea.PorcentajeAvance = 100;
        }

        return new ApiResponse<bool>(true, "Estado actualizado", true);
    }

    private static TareaDto MapToDto(Tarea tarea)
    {
        return new TareaDto(
            tarea.Id,
            tarea.UsuarioId,
            tarea.CategoriaId,
            tarea.Categoria?.Nombre,
            tarea.Categoria?.Color,
            tarea.Titulo,
            tarea.Descripcion,
            tarea.TipoTarea,
            tarea.FechaInicio,
            tarea.FechaFin,
            tarea.HoraInicio,
            tarea.HoraFin,
            tarea.TiempoEstimadoMinutos,
            tarea.DiasSemana,
            tarea.Prioridad,
            tarea.Estado,
            tarea.PorcentajeAvance,
            tarea.FechaCreacion,
            tarea.FechaActualizacion,
            tarea.FechaCompletada
        );
    }

    private static ChecklistItemDto MapChecklistItemToDto(ChecklistItem item)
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

    private static NotasTareaDto MapNotaToDto(NotasTarea nota)
    {
        return new NotasTareaDto(
            nota.Id,
            nota.TareaId,
            nota.Contenido,
            nota.FechaCreacion
        );
    }

    private static TareaDependenciaDto MapDependenciaToDto(TareaDependencia dep)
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
