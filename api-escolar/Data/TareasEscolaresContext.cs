using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using api_escolar.Models;

namespace api_escolar.Data;

public partial class TareasEscolaresContext : DbContext
{
    public TareasEscolaresContext(DbContextOptions<TareasEscolaresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Materia> Materias { get; set; }

    public virtual DbSet<Tarea> Tareas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Materia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Materias__3214EC0724A13923");

            entity.HasIndex(e => e.UsuarioId, "IX_Materias_UsuarioId");

            entity.Property(e => e.Color)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Profesor).HasMaxLength(150);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Materia)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Materias_Usuarios");
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tareas__3214EC0795F3C028");

            entity.HasIndex(e => e.MateriaId, "IX_Tareas_MateriaId");

            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Prioridad).HasDefaultValue((byte)1);
            entity.Property(e => e.Titulo).HasMaxLength(150);

            entity.HasOne(d => d.Materia).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.MateriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tareas_Materias");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC079A36F4B1");

            entity.HasIndex(e => e.Correo, "UQ_Usuarios_Correo").IsUnique();

            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
