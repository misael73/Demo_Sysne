using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for Tarea operations
/// </summary>
public interface ITareaService
{
    Task<ApiResponse<TareaDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<TareaDto>>> GetByUsuarioIdAsync(int usuarioId);
    Task<ApiResponse<List<TareaDto>>> GetByEstadoAsync(int usuarioId, string estado);
    Task<ApiResponse<List<TareaDto>>> GetByPrioridadAsync(int usuarioId, string prioridad);
    Task<ApiResponse<List<TareaDto>>> GetByCategoriaIdAsync(int categoriaId);
    Task<ApiResponse<TareaCompleteDto>> GetCompleteAsync(int id);
    Task<ApiResponse<TareaDto>> CreateAsync(TareaCreateDto dto);
    Task<ApiResponse<TareaDto>> UpdateAsync(int id, TareaUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<TareaDto>> CambiarEstadoAsync(int id, string nuevoEstado);
}
