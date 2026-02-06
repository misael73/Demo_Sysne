using Server.DTOs;

namespace Server.Services.Interfaces;

/// <summary>
/// Service interface for Usuario operations
/// </summary>
public interface IUsuarioService
{
    Task<ApiResponse<UsuarioDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<UsuarioDto>>> GetAllAsync();
    Task<ApiResponse<UsuarioDto>> CreateAsync(UsuarioCreateDto dto);
    Task<ApiResponse<UsuarioDto>> UpdateAsync(int id, UsuarioUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<LoginResponseDto>> LoginAsync(UsuarioLoginDto dto);
    Task<ApiResponse<bool>> ChangePasswordAsync(int id, string currentPassword, string newPassword);
}
