using BD.Models;
using BD.Repositories.Interfaces;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for NotasTarea operations
/// </summary>
public class NotasTareaService : INotasTareaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotasTareaService> _logger;

    public NotasTareaService(IUnitOfWork unitOfWork, ILogger<NotasTareaService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<NotasTareaDto>> GetByIdAsync(int id)
    {
        try
        {
            var nota = await _unitOfWork.NotasTareas.GetByIdAsync(id);
            
            if (nota == null)
                return new ApiResponse<NotasTareaDto>(false, "Nota no encontrada", null);

            return new ApiResponse<NotasTareaDto>(true, "Nota encontrada", MapToDto(nota));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener nota {Id}", id);
            return new ApiResponse<NotasTareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<NotasTareaDto>>> GetByTareaIdAsync(int tareaId)
    {
        try
        {
            var notas = await _unitOfWork.NotasTareas.GetByTareaIdOrderedByDateAsync(tareaId);
            var dtos = notas.Select(MapToDto).ToList();
            
            return new ApiResponse<List<NotasTareaDto>>(true, "Notas obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener notas de la tarea {TareaId}", tareaId);
            return new ApiResponse<List<NotasTareaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<NotasTareaDto>> CreateAsync(NotasTareaCreateDto dto)
    {
        try
        {
            // Validate task exists
            var tarea = await _unitOfWork.Tareas.GetByIdAsync(dto.TareaId);
            if (tarea == null)
                return new ApiResponse<NotasTareaDto>(false, "Tarea no encontrada", null);

            var nota = new NotasTarea
            {
                TareaId = dto.TareaId,
                Contenido = dto.Contenido,
                FechaCreacion = DateTime.UtcNow
            };

            await _unitOfWork.NotasTareas.AddAsync(nota);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Nota creada: {Id}", nota.Id);
            
            return new ApiResponse<NotasTareaDto>(true, "Nota creada exitosamente", MapToDto(nota));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear nota");
            return new ApiResponse<NotasTareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<NotasTareaDto>> UpdateAsync(int id, NotasTareaUpdateDto dto)
    {
        try
        {
            var nota = await _unitOfWork.NotasTareas.GetByIdAsync(id);
            
            if (nota == null)
                return new ApiResponse<NotasTareaDto>(false, "Nota no encontrada", null);

            if (!string.IsNullOrEmpty(dto.Contenido))
                nota.Contenido = dto.Contenido;

            _unitOfWork.NotasTareas.Update(nota);
            await _unitOfWork.SaveChangesAsync();

            return new ApiResponse<NotasTareaDto>(true, "Nota actualizada", MapToDto(nota));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar nota {Id}", id);
            return new ApiResponse<NotasTareaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var nota = await _unitOfWork.NotasTareas.GetByIdAsync(id);
            
            if (nota == null)
                return new ApiResponse<bool>(false, "Nota no encontrada", false);

            _unitOfWork.NotasTareas.Remove(nota);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Nota eliminada: {Id}", id);
            
            return new ApiResponse<bool>(true, "Nota eliminada", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar nota {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    private static NotasTareaDto MapToDto(NotasTarea nota)
    {
        return new NotasTareaDto(
            nota.Id,
            nota.TareaId,
            nota.Contenido,
            nota.FechaCreacion
        );
    }
}
