using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class TareaDependencia
{
    public int Id { get; set; }

    public int TareaId { get; set; }

    public int DependeDeTareaId { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Tarea DependeDeTarea { get; set; } = null!;

    public virtual Tarea Tarea { get; set; } = null!;
}
