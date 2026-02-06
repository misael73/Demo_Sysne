namespace Client.Models;

// ==================== API RESPONSE ====================

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data
);

// ==================== USUARIO ====================

public record UsuarioDto(
    int Id,
    string Nombre,
    string Email,
    DateTime? FechaRegistro,
    bool? Activo
);

public record UsuarioCreateDto(
    string Nombre,
    string Email,
    string Password
);

public record UsuarioUpdateDto(
    string? Nombre,
    string? Email,
    bool? Activo
);

public record UsuarioLoginDto(
    string Email,
    string Password
);

public record LoginResponseDto(
    int UsuarioId,
    string Nombre,
    string Email,
    string Message
);

// ==================== CATEGORIA ====================

public record CategoriaDto(
    int Id,
    int UsuarioId,
    string Nombre,
    string? Color,
    int TareasCount
);

public record CategoriaCreateDto(
    int UsuarioId,
    string Nombre,
    string? Color
);

public record CategoriaUpdateDto(
    string? Nombre,
    string? Color
);

// ==================== TAREA ====================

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
    int UsuarioId,
    int? CategoriaId,
    string Titulo,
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
    string? Titulo,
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

// ==================== CHECKLIST ITEM ====================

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
    int TareaId,
    string Descripcion,
    int? Orden
);

public record ChecklistItemUpdateDto(
    string? Descripcion,
    bool? Completado,
    int? Orden
);

// ==================== NOTAS TAREA ====================

public record NotasTareaDto(
    int Id,
    int TareaId,
    string Contenido,
    DateTime? FechaCreacion
);

public record NotasTareaCreateDto(
    int TareaId,
    string Contenido
);

// ==================== TAREA DEPENDENCIA ====================

public record TareaDependenciaDto(
    int Id,
    int TareaId,
    int DependeDeTareaId,
    string? TareaDependienteTitulo,
    string? TareaDependienteEstado,
    DateTime? FechaCreacion
);

public record TareaDependenciaCreateDto(
    int TareaId,
    int DependeDeTareaId
);
