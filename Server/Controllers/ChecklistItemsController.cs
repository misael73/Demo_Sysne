using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services.Interfaces;

namespace Server.Controllers;

/// <summary>
/// API Controller for ChecklistItem operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ChecklistItemsController : ControllerBase
{
    private readonly IChecklistItemService _checklistItemService;

    public ChecklistItemsController(IChecklistItemService checklistItemService)
    {
        _checklistItemService = checklistItemService ?? throw new ArgumentNullException(nameof(checklistItemService));
    }

    /// <summary>
    /// Get checklist item by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ChecklistItemDto>>> GetById(int id)
    {
        var result = await _checklistItemService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get all checklist items for a task
    /// </summary>
    [HttpGet("tarea/{tareaId}")]
    public async Task<ActionResult<ApiResponse<List<ChecklistItemDto>>>> GetByTareaId(int tareaId)
    {
        var result = await _checklistItemService.GetByTareaIdAsync(tareaId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Create a new checklist item
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ChecklistItemDto>>> Create([FromBody] ChecklistItemCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<ChecklistItemDto>(false, "Datos inválidos", null));

        var result = await _checklistItemService.CreateAsync(dto);
        return result.Success 
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) 
            : BadRequest(result);
    }

    /// <summary>
    /// Update a checklist item
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ChecklistItemDto>>> Update(int id, [FromBody] ChecklistItemUpdateDto dto)
    {
        var result = await _checklistItemService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Delete a checklist item
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var result = await _checklistItemService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Toggle checklist item completed status
    /// </summary>
    [HttpPatch("{id}/toggle")]
    public async Task<ActionResult<ApiResponse<ChecklistItemDto>>> Toggle(int id)
    {
        var result = await _checklistItemService.ToggleCompletadoAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
