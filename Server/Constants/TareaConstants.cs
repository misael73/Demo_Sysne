namespace Server.Constants;

/// <summary>
/// Constants for task-related validation values
/// </summary>
public static class TareaConstants
{
    /// <summary>
    /// Valid task states
    /// </summary>
    public static readonly string[] ValidEstados = ["pendiente", "en_progreso", "completada", "cancelada", "bloqueada"];

    /// <summary>
    /// Valid task priorities
    /// </summary>
    public static readonly string[] ValidPrioridades = ["baja", "media", "alta"];

    /// <summary>
    /// Valid task types
    /// </summary>
    public static readonly string[] ValidTiposTarea = ["normal", "programada", "checklist"];
}
