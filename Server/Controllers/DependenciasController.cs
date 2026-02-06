using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Controllers;

/// <summary>
/// API Controller for TareaDependencia operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DependenciasController : ControllerBase
{
    private readonly ITareaDependenciaService _dependenciaService;

    public DependenciasController(ITareaDependenciaService dependenciaService)
    {
        _dependenciaService = dependenciaService ?? throw new ArgumentNullException(nameof(dependenciaService));
    }

    /// <summary>
    /// Get dependency by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TareaDependenciaDto>>> GetById(int id)
    {
        var result = await _dependenciaService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get all dependencies for a task (tasks this task depends on)
    /// </summary>
    [HttpGet("tarea/{tareaId}/dependencias")]
    public async Task<ActionResult<ApiResponse<List<TareaDependenciaDto>>>> GetDependenciasByTareaId(int tareaId)
    {
        var result = await _dependenciaService.GetDependenciasByTareaIdAsync(tareaId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get all tasks that depend on this task
    /// </summary>
    [HttpGet("tarea/{tareaId}/dependientes")]
    public async Task<ActionResult<ApiResponse<List<TareaDependenciaDto>>>> GetDependientesByTareaId(int tareaId)
    {
        var result = await _dependenciaService.GetDependientesByTareaIdAsync(tareaId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Check if a task can be started (all dependencies completed)
    /// </summary>
    [HttpGet("tarea/{tareaId}/can-start")]
    public async Task<ActionResult<ApiResponse<bool>>> CanStartTarea(int tareaId)
    {
        var result = await _dependenciaService.CanStartTareaAsync(tareaId);
        return Ok(result);
    }

    /// <summary>
    /// Create a new dependency
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TareaDependenciaDto>>> Create([FromBody] TareaDependenciaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<TareaDependenciaDto>(false, "Datos inválidos", null));

        var result = await _dependenciaService.CreateAsync(dto);
        return result.Success 
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) 
            : BadRequest(result);
    }

    /// <summary>
    /// Delete a dependency
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var result = await _dependenciaService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
