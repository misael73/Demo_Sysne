using System.ComponentModel.DataAnnotations;

namespace Server.DTOs;

// ==================== USUARIO DTOs ====================

public record UsuarioDto(
    int Id,
    string Nombre,
    string Email,
    DateTime? FechaRegistro,
    bool? Activo
);

public record UsuarioCreateDto(
    [Required][StringLength(100)] string Nombre,
    [Required][EmailAddress][StringLength(150)] string Email,
    [Required][MinLength(6)] string Password
);

public record UsuarioUpdateDto(
    [StringLength(100)] string? Nombre,
    [EmailAddress][StringLength(150)] string? Email,
    bool? Activo
);

public record UsuarioLoginDto(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record LoginResponseDto(
    int UsuarioId,
    string Nombre,
    string Email,
    string Message
);

// ==================== CATEGORIA DTOs ====================

public record CategoriaDto(
    int Id,
    int UsuarioId,
    string Nombre,
    string? Color,
    int TareasCount
);

public record CategoriaCreateDto(
    [Required] int UsuarioId,
    [Required][StringLength(50)] string Nombre,
    [StringLength(7)] string? Color
);

public record CategoriaUpdateDto(
    [StringLength(50)] string? Nombre,
    [StringLength(7)] string? Color
);

// ==================== TAREA DTOs ====================

public record TareaDto(
    int Id,
    int UsuarioId,
    int? CategoriaId,
    string? CategoriaNombre,
    string? CategoriaColor,
    string Titulo,
    string? Descripcion,
    string? TipoTarea,
    DateOnly? FechaInicio,
    DateOnly? FechaFin,
    TimeOnly? HoraInicio,
    TimeOnly? HoraFin,
    int? TiempoEstimadoMinutos,
    string? DiasSemana,
    string? Prioridad,
    string? Estado,
    decimal? PorcentajeAvance,
    DateTime? FechaCreacion,
    DateTime? FechaActualizacion,
    DateTime? FechaCompletada
);

public record TareaCreateDto(
    [Required] int UsuarioId,
    int? CategoriaId,
    [Required][StringLength(200)] string Titulo,
    string? Descripcion,
    string? TipoTarea,
    DateOnly? FechaInicio,
    DateOnly? FechaFin,
    TimeOnly? HoraInicio,
    TimeOnly? HoraFin,
    int? TiempoEstimadoMinutos,
    string? DiasSemana,
    string? Prioridad
);

public record TareaUpdateDto(
    int? CategoriaId,
    [StringLength(200)] string? Titulo,
    string? Descripcion,
    string? TipoTarea,
    DateOnly? FechaInicio,
    DateOnly? FechaFin,
    TimeOnly? HoraInicio,
    TimeOnly? HoraFin,
    int? TiempoEstimadoMinutos,
    string? DiasSemana,
    string? Prioridad,
    string? Estado
);

public record TareaCompleteDto(
    TareaDto Tarea,
    List<ChecklistItemDto> ChecklistItems,
    List<NotasTareaDto> Notas,
    List<TareaDependenciaDto> Dependencias,
    bool EsBloqueada,
    List<DependenciaInfoDto>? DependenciasInfo
);

/// <summary>
/// DTO for showing dependency blocking status
/// </summary>
public record DependenciaInfoDto(
    int TareaId,
    string Titulo,
    string Estado,
    bool Completada
);

// ==================== CHECKLIST ITEM DTOs ====================

public record ChecklistItemDto(
    int Id,
    int TareaId,
    string Descripcion,
    bool? Completado,
    int? Orden,
    DateTime? FechaCompletado,
    DateTime? FechaCreacion
);

public record ChecklistItemCreateDto(
    [Required] int TareaId,
    [Required][StringLength(255)] string Descripcion,
    int? Orden
);

public record ChecklistItemUpdateDto(
    [StringLength(255)] string? Descripcion,
    bool? Completado,
    int? Orden
);

// ==================== NOTAS TAREA DTOs ====================

public record NotasTareaDto(
    int Id,
    int TareaId,
    string Contenido,
    DateTime? FechaCreacion
);

public record NotasTareaCreateDto(
    [Required] int TareaId,
    [Required] string Contenido
);

public record NotasTareaUpdateDto(
    string? Contenido
);

// ==================== TAREA DEPENDENCIA DTOs ====================

public record TareaDependenciaDto(
    int Id,
    int TareaId,
    int DependeDeTareaId,
    string? TareaDependienteTitulo,
    string? TareaDependienteEstado,
    DateTime? FechaCreacion
);

public record TareaDependenciaCreateDto(
    [Required] int TareaId,
    [Required] int DependeDeTareaId
);

// ==================== RESPONSE DTOs ====================

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data
);

public record PaginatedResponse<T>(
    bool Success,
    string Message,
    List<T> Data,
    int TotalCount,
    int Page,
    int PageSize
);
