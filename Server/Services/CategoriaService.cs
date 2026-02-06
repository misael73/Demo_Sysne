using BD.Models;
using BD.Repositories.Interfaces;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Services;

/// <summary>
/// Service implementation for Categoria operations
/// </summary>
public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CategoriaService> _logger;

    public CategoriaService(IUnitOfWork unitOfWork, ILogger<CategoriaService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ApiResponse<CategoriaDto>> GetByIdAsync(int id)
    {
        try
        {
            var categoria = await _unitOfWork.Categorias.GetWithTareasAsync(id);
            
            if (categoria == null)
                return new ApiResponse<CategoriaDto>(false, "Categoría no encontrada", null);

            return new ApiResponse<CategoriaDto>(true, "Categoría encontrada", MapToDto(categoria));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categoría {Id}", id);
            return new ApiResponse<CategoriaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<List<CategoriaDto>>> GetByUsuarioIdAsync(int usuarioId)
    {
        try
        {
            var categorias = await _unitOfWork.Categorias.GetByUsuarioIdAsync(usuarioId);
            
            // Get task counts for each category
            var dtos = new List<CategoriaDto>();
            foreach (var cat in categorias)
            {
                var catWithTareas = await _unitOfWork.Categorias.GetWithTareasAsync(cat.Id);
                if (catWithTareas != null)
                    dtos.Add(MapToDto(catWithTareas));
            }
            
            return new ApiResponse<List<CategoriaDto>>(true, "Categorías obtenidas", dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categorías del usuario {UsuarioId}", usuarioId);
            return new ApiResponse<List<CategoriaDto>>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<CategoriaDto>> CreateAsync(CategoriaCreateDto dto)
    {
        try
        {
            // Validate user exists
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(dto.UsuarioId);
            if (usuario == null)
                return new ApiResponse<CategoriaDto>(false, "Usuario no encontrado", null);

            // Check for duplicate name
            if (await _unitOfWork.Categorias.NombreExistsForUserAsync(dto.Nombre, dto.UsuarioId))
                return new ApiResponse<CategoriaDto>(false, "Ya existe una categoría con ese nombre", null);

            var categoria = new Categoria
            {
                UsuarioId = dto.UsuarioId,
                Nombre = dto.Nombre,
                Color = dto.Color ?? "#3498db"
            };

            await _unitOfWork.Categorias.AddAsync(categoria);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Categoría creada: {Id} - {Nombre}", categoria.Id, categoria.Nombre);
            
            return new ApiResponse<CategoriaDto>(true, "Categoría creada exitosamente", MapToDto(categoria));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear categoría");
            return new ApiResponse<CategoriaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<CategoriaDto>> UpdateAsync(int id, CategoriaUpdateDto dto)
    {
        try
        {
            var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
            
            if (categoria == null)
                return new ApiResponse<CategoriaDto>(false, "Categoría no encontrada", null);

            if (!string.IsNullOrEmpty(dto.Nombre))
            {
                if (await _unitOfWork.Categorias.NombreExistsForUserAsync(dto.Nombre, categoria.UsuarioId, id))
                    return new ApiResponse<CategoriaDto>(false, "Ya existe una categoría con ese nombre", null);
                categoria.Nombre = dto.Nombre;
            }

            if (!string.IsNullOrEmpty(dto.Color))
                categoria.Color = dto.Color;

            _unitOfWork.Categorias.Update(categoria);
            await _unitOfWork.SaveChangesAsync();

            return new ApiResponse<CategoriaDto>(true, "Categoría actualizada", MapToDto(categoria));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar categoría {Id}", id);
            return new ApiResponse<CategoriaDto>(false, "Error interno del servidor", null);
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        try
        {
            var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
            
            if (categoria == null)
                return new ApiResponse<bool>(false, "Categoría no encontrada", false);

            _unitOfWork.Categorias.Remove(categoria);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Categoría eliminada: {Id}", id);
            
            return new ApiResponse<bool>(true, "Categoría eliminada", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar categoría {Id}", id);
            return new ApiResponse<bool>(false, "Error interno del servidor", false);
        }
    }

    private static CategoriaDto MapToDto(Categoria categoria)
    {
        return new CategoriaDto(
            categoria.Id,
            categoria.UsuarioId,
            categoria.Nombre,
            categoria.Color,
            categoria.Tareas?.Count ?? 0
        );
    }
}
