using System;
using System.Collections.Generic;
using BD.Models;
using Microsoft.EntityFrameworkCore;

namespace BD.Data;

public partial class GestionTareasDbContext : DbContext
{
    public GestionTareasDbContext()
    {
    }

    public GestionTareasDbContext(DbContextOptions<GestionTareasDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<ChecklistItem> ChecklistItems { get; set; }

    public virtual DbSet<NotasTarea> NotasTareas { get; set; }

    public virtual DbSet<Tarea> Tareas { get; set; }

    public virtual DbSet<TareaDependencia> TareaDependencias { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__categori__3213E83F20D9D224");

            entity.ToTable("categorias");

            entity.HasIndex(e => e.UsuarioId, "IX_categorias_usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Color)
                .HasMaxLength(7)
                .HasDefaultValue("#3498db")
                .HasColumnName("color");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Categoria)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_categorias_usuario");
        });

        modelBuilder.Entity<ChecklistItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__checklis__3213E83F2DCA0895");

            entity.ToTable("checklist_items");

            entity.HasIndex(e => e.TareaId, "IX_checklist_tarea");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Completado)
                .HasDefaultValue(false)
                .HasColumnName("completado");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaCompletado).HasColumnName("fecha_completado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Orden)
                .HasDefaultValue(0)
                .HasColumnName("orden");
            entity.Property(e => e.TareaId).HasColumnName("tarea_id");

            entity.HasOne(d => d.Tarea).WithMany(p => p.ChecklistItems)
                .HasForeignKey(d => d.TareaId)
                .HasConstraintName("FK_checklist_tarea");
        });

        modelBuilder.Entity<NotasTarea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__notas_ta__3213E83F0E177A74");

            entity.ToTable("notas_tarea");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contenido).HasColumnName("contenido");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.TareaId).HasColumnName("tarea_id");

            entity.HasOne(d => d.Tarea).WithMany(p => p.NotasTareas)
                .HasForeignKey(d => d.TareaId)
                .HasConstraintName("FK_notas_tarea");
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tareas__3213E83F03E4C565");

            entity.ToTable("tareas");

            entity.HasIndex(e => e.Estado, "IX_tareas_estado");

            entity.HasIndex(e => e.TipoTarea, "IX_tareas_tipo");

            entity.HasIndex(e => e.UsuarioId, "IX_tareas_usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoriaId).HasColumnName("categoria_id");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.DiasSemana)
                .HasMaxLength(20)
                .HasColumnName("dias_semana");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaActualizacion).HasColumnName("fecha_actualizacion");
            entity.Property(e => e.FechaCompletada).HasColumnName("fecha_completada");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.HoraFin).HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio).HasColumnName("hora_inicio");
            entity.Property(e => e.PorcentajeAvance)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("porcentaje_avance");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(10)
                .HasDefaultValue("media")
                .HasColumnName("prioridad");
            entity.Property(e => e.TiempoEstimadoMinutos).HasColumnName("tiempo_estimado_minutos");
            entity.Property(e => e.TipoTarea)
                .HasMaxLength(20)
                .HasDefaultValue("normal")
                .HasColumnName("tipo_tarea");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .HasColumnName("titulo");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_tareas_categoria");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tareas_usuario");
        });

        modelBuilder.Entity<TareaDependencia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tarea_de__3213E83F633F1462");

            entity.ToTable("tarea_dependencias");

            entity.HasIndex(e => e.DependeDeTareaId, "IX_dependencias_depende");

            entity.HasIndex(e => e.TareaId, "IX_dependencias_tarea");

            entity.HasIndex(e => new { e.TareaId, e.DependeDeTareaId }, "UQ_dependencia").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DependeDeTareaId).HasColumnName("depende_de_tarea_id");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.TareaId).HasColumnName("tarea_id");

            entity.HasOne(d => d.DependeDeTarea).WithMany(p => p.TareaDependenciaDependeDeTareas)
                .HasForeignKey(d => d.DependeDeTareaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_dependencia_depende");

            entity.HasOne(d => d.Tarea).WithMany(p => p.TareaDependenciaTareas)
                .HasForeignKey(d => d.TareaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_dependencia_tarea");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__usuarios__3213E83FF476394E");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Email, "UQ__usuarios__AB6E6164D2D1DD4B").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
