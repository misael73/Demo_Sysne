using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Controllers;

/// <summary>
/// API Controller for Tarea operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly ITareaService _tareaService;

    public TareasController(ITareaService tareaService)
    {
        _tareaService = tareaService ?? throw new ArgumentNullException(nameof(tareaService));
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TareaDto>>> GetById(int id)
    {
        var result = await _tareaService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get complete task info (with checklist, notes, dependencies)
    /// </summary>
    [HttpGet("{id}/complete")]
    public async Task<ActionResult<ApiResponse<TareaCompleteDto>>> GetComplete(int id)
    {
        var result = await _tareaService.GetCompleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get all tasks for a user
    /// </summary>
    [HttpGet("usuario/{usuarioId}")]
    public async Task<ActionResult<ApiResponse<List<TareaDto>>>> GetByUsuarioId(int usuarioId)
    {
        var result = await _tareaService.GetByUsuarioIdAsync(usuarioId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get tasks by status for a user
    /// </summary>
    [HttpGet("usuario/{usuarioId}/estado/{estado}")]
    public async Task<ActionResult<ApiResponse<List<TareaDto>>>> GetByEstado(int usuarioId, string estado)
    {
        var result = await _tareaService.GetByEstadoAsync(usuarioId, estado);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get tasks by priority for a user
    /// </summary>
    [HttpGet("usuario/{usuarioId}/prioridad/{prioridad}")]
    public async Task<ActionResult<ApiResponse<List<TareaDto>>>> GetByPrioridad(int usuarioId, string prioridad)
    {
        var result = await _tareaService.GetByPrioridadAsync(usuarioId, prioridad);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get tasks by category
    /// </summary>
    [HttpGet("categoria/{categoriaId}")]
    public async Task<ActionResult<ApiResponse<List<TareaDto>>>> GetByCategoriaId(int categoriaId)
    {
        var result = await _tareaService.GetByCategoriaIdAsync(categoriaId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TareaDto>>> Create([FromBody] TareaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<TareaDto>(false, "Datos inválidos", null));

        var result = await _tareaService.CreateAsync(dto);
        return result.Success 
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) 
            : BadRequest(result);
    }

    /// <summary>
    /// Update a task
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TareaDto>>> Update(int id, [FromBody] TareaUpdateDto dto)
    {
        var result = await _tareaService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var result = await _tareaService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Change task status
    /// </summary>
    [HttpPatch("{id}/estado/{nuevoEstado}")]
    public async Task<ActionResult<ApiResponse<TareaDto>>> CambiarEstado(int id, string nuevoEstado)
    {
        var result = await _tareaService.CambiarEstadoAsync(id, nuevoEstado);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
