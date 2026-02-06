using BD.Models;
using BD.Repositories.Interfaces;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for Usuario operations
/// </summary>
public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(IUnitOfWork unitOfWork, ILogger<UsuarioService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<UsuarioDto>> GetByIdAsync(int id)
    {
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
            
            if (usuario == null)
                return new ApiResponse<UsuarioDto>(false, "Usuario no encontrado", null);

            return new ApiResponse<UsuarioDto>(true, "Usuario encontrado", MapToDto(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuario {Id}", id);
            return new ApiResponse<UsuarioDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<UsuarioDto>>> GetAllAsync()
    {
        try
        {
            var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
            var dtos = usuarios.Select(MapToDto).ToList();
            
            return new ApiResponse<List<UsuarioDto>>(true, "Usuarios obtenidos", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuarios");
            return new ApiResponse<List<UsuarioDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<UsuarioDto>> CreateAsync(UsuarioCreateDto dto)
    {
        try
        {
            if (await _unitOfWork.Usuarios.EmailExistsAsync(dto.Email))
                return new ApiResponse<UsuarioDto>(false, "El email ya está registrado", null);

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            await _unitOfWork.Usuarios.AddAsync(usuario);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Usuario creado: {Email}", usuario.Email);
            
            return new ApiResponse<UsuarioDto>(true, "Usuario creado exitosamente", MapToDto(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear usuario");
            return new ApiResponse<UsuarioDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<UsuarioDto>> UpdateAsync(int id, UsuarioUpdateDto dto)
    {
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
            
            if (usuario == null)
                return new ApiResponse<UsuarioDto>(false, "Usuario no encontrado", null);

            if (!string.IsNullOrEmpty(dto.Email) && 
                await _unitOfWork.Usuarios.EmailExistsAsync(dto.Email, id))
                return new ApiResponse<UsuarioDto>(false, "El email ya está en uso", null);

            if (!string.IsNullOrEmpty(dto.Nombre))
                usuario.Nombre = dto.Nombre;
            
            if (!string.IsNullOrEmpty(dto.Email))
                usuario.Email = dto.Email.ToLower();
            
            if (dto.Activo.HasValue)
                usuario.Activo = dto.Activo;

            _unitOfWork.Usuarios.Update(usuario);
            await _unitOfWork.SaveChangesAsync();

            return new ApiResponse<UsuarioDto>(true, "Usuario actualizado", MapToDto(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar usuario {Id}", id);
            return new ApiResponse<UsuarioDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
            
            if (usuario == null)
                return new ApiResponse<bool>(false, "Usuario no encontrado", false);

            _unitOfWork.Usuarios.Remove(usuario);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Usuario eliminado: {Id}", id);
            
            return new ApiResponse<bool>(true, "Usuario eliminado", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar usuario {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(UsuarioLoginDto dto)
    {
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByEmailAsync(dto.Email);
            
            if (usuario == null)
                return new ApiResponse<LoginResponseDto>(false, "Credenciales inválidas", null);

            if (usuario.Activo != true)
                return new ApiResponse<LoginResponseDto>(false, "Usuario inactivo", null);

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
                return new ApiResponse<LoginResponseDto>(false, "Credenciales inválidas", null);

            var response = new LoginResponseDto(
                usuario.Id,
                usuario.Nombre,
                usuario.Email,
                "Login exitoso"
            );

            _logger.LogInformation("Login exitoso: {Email}", usuario.Email);
            
            return new ApiResponse<LoginResponseDto>(true, "Login exitoso", response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en login para {Email}", dto.Email);
            return new ApiResponse<LoginResponseDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> ChangePasswordAsync(int id, string currentPassword, string newPassword)
    {
        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
            
            if (usuario == null)
                return new ApiResponse<bool>(false, "Usuario no encontrado", false);

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, usuario.PasswordHash))
                return new ApiResponse<bool>(false, "Contraseña actual incorrecta", false);

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _unitOfWork.Usuarios.Update(usuario);
            await _unitOfWork.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Contraseña actualizada", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cambiar contraseña del usuario {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    private static UsuarioDto MapToDto(Usuario usuario)
    {
        return new UsuarioDto(
            usuario.Id,
            usuario.Nombre,
            usuario.Email,
            usuario.FechaRegistro,
            usuario.Activo
        );
    }
}
