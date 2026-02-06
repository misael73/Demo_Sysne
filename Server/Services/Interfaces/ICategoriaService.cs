using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for Categoria operations
/// </summary>
public interface ICategoriaService
{
    Task<ApiResponse<CategoriaDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<CategoriaDto>>> GetByUsuarioIdAsync(int usuarioId);
    Task<ApiResponse<CategoriaDto>> CreateAsync(CategoriaCreateDto dto);
    Task<ApiResponse<CategoriaDto>> UpdateAsync(int id, CategoriaUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
