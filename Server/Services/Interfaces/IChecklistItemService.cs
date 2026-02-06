using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for ChecklistItem operations
/// </summary>
public interface IChecklistItemService
{
    Task<ApiResponse<ChecklistItemDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<ChecklistItemDto>>> GetByTareaIdAsync(int tareaId);
    Task<ApiResponse<ChecklistItemDto>> CreateAsync(ChecklistItemCreateDto dto);
    Task<ApiResponse<ChecklistItemDto>> UpdateAsync(int id, ChecklistItemUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<ChecklistItemDto>> ToggleCompletadoAsync(int id);
}
