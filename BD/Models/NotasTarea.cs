using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class NotasTarea
{
    public int Id { get; set; }

    public int TareaId { get; set; }

    public string Contenido { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public virtual Tarea Tarea { get; set; } = null!;
}
