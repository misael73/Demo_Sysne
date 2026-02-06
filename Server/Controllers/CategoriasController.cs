using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Controllers;

/// <summary>
/// API Controller for Categoria operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService ?? throw new ArgumentNullException(nameof(categoriaService));
    }

    /// <summary>
    /// Get category by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> GetById(int id)
    {
        var result = await _categoriaService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get all categories for a user
    /// </summary>
    [HttpGet("usuario/{usuarioId}")]
    public async Task<ActionResult<ApiResponse<List<CategoriaDto>>>> GetByUsuarioId(int usuarioId)
    {
        var result = await _categoriaService.GetByUsuarioIdAsync(usuarioId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Create a new category
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> Create([FromBody] CategoriaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<CategoriaDto>(false, "Datos inválidos", null));

        var result = await _categoriaService.CreateAsync(dto);
        return result.Success 
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) 
            : BadRequest(result);
    }

    /// <summary>
    /// Update a category
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> Update(int id, [FromBody] CategoriaUpdateDto dto)
    {
        var result = await _categoriaService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Delete a category
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var result = await _categoriaService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
