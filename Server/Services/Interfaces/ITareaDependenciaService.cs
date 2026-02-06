using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for TareaDependencia operations
/// </summary>
public interface ITareaDependenciaService
{
    Task<ApiResponse<TareaDependenciaDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<TareaDependenciaDto>>> GetDependenciasByTareaIdAsync(int tareaId);
    Task<ApiResponse<List<TareaDependenciaDto>>> GetDependientesByTareaIdAsync(int tareaId);
    Task<ApiResponse<TareaDependenciaDto>> CreateAsync(TareaDependenciaCreateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<bool>> CanStartTareaAsync(int tareaId);
}
