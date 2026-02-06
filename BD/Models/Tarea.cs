using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class Tarea
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public int? CategoriaId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? TipoTarea { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public TimeOnly? HoraInicio { get; set; }

    public TimeOnly? HoraFin { get; set; }

    public int? TiempoEstimadoMinutos { get; set; }

    public string? DiasSemana { get; set; }

    public string? Prioridad { get; set; }

    public string? Estado { get; set; }

    public decimal? PorcentajeAvance { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public DateTime? FechaCompletada { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<ChecklistItem> ChecklistItems { get; set; } = new List<ChecklistItem>();

    public virtual ICollection<NotasTarea> NotasTareas { get; set; } = new List<NotasTarea>();

    public virtual ICollection<TareaDependencia> TareaDependenciaDependeDeTareas { get; set; } = new List<TareaDependencia>();

    public virtual ICollection<TareaDependencia> TareaDependenciaTareas { get; set; } = new List<TareaDependencia>();

    public virtual Usuario Usuario { get; set; } = null!;
}
