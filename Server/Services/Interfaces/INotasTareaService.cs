using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for NotasTarea operations
/// </summary>
public interface INotasTareaService
{
    Task<ApiResponse<NotasTareaDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<NotasTareaDto>>> GetByTareaIdAsync(int tareaId);
    Task<ApiResponse<NotasTareaDto>> CreateAsync(NotasTareaCreateDto dto);
    Task<ApiResponse<NotasTareaDto>> UpdateAsync(int id, NotasTareaUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
