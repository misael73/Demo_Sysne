using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Controllers;

/// <summary>
/// API Controller for NotasTarea operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NotasController : ControllerBase
{
    private readonly INotasTareaService _notasTareaService;

    public NotasController(INotasTareaService notasTareaService)
    {
        _notasTareaService = notasTareaService ?? throw new ArgumentNullException(nameof(notasTareaService));
    }

    /// <summary>
    /// Get note by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<NotasTareaDto>>> GetById(int id)
    {
        var result = await _notasTareaService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get all notes for a task
    /// </summary>
    [HttpGet("tarea/{tareaId}")]
    public async Task<ActionResult<ApiResponse<List<NotasTareaDto>>>> GetByTareaId(int tareaId)
    {
        var result = await _notasTareaService.GetByTareaIdAsync(tareaId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Create a new note
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<NotasTareaDto>>> Create([FromBody] NotasTareaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<NotasTareaDto>(false, "Datos inválidos", null));

        var result = await _notasTareaService.CreateAsync(dto);
        return result.Success 
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) 
            : BadRequest(result);
    }

    /// <summary>
    /// Update a note
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<NotasTareaDto>>> Update(int id, [FromBody] NotasTareaUpdateDto dto)
    {
        var result = await _notasTareaService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Delete a note
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var result = await _notasTareaService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
