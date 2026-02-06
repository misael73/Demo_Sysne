using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class Categoria
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();

    public virtual Usuario Usuario { get; set; } = null!;
}
