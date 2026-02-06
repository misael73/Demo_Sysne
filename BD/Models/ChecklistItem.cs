using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class ChecklistItem
{
    public int Id { get; set; }

    public int TareaId { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool? Completado { get; set; }

    public int? Orden { get; set; }

    public DateTime? FechaCompletado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Tarea Tarea { get; set; } = null!;
}
