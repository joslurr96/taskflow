using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Entities;

namespace TaskFlow.Data.Generated.Context;

public partial class TaskFlowScaffoldDbContext : DbContext
{
    public TaskFlowScaffoldDbContext(DbContextOptions<TaskFlowScaffoldDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Incidencium> Incidencia { get; set; }

    public virtual DbSet<Tarea> Tareas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incidencium>(entity =>
        {
            entity.HasKey(e => e.IdIncidencia).HasName("PK__Incidenc__542A8F6C3E3CBE8D");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("ABIERTA");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(10)
                .HasDefaultValue("MEDIA");
            entity.Property(e => e.RutaFotografia).HasMaxLength(500);
            entity.Property(e => e.Titulo).HasMaxLength(200);

            entity.HasOne(d => d.IdCreadorNavigation).WithMany(p => p.IncidenciumIdCreadorNavigations)
                .HasForeignKey(d => d.IdCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Incidencia_Creador");

            entity.HasOne(d => d.IdResponsableNavigation).WithMany(p => p.IncidenciumIdResponsableNavigations)
                .HasForeignKey(d => d.IdResponsable)
                .HasConstraintName("FK_Incidencia_Responsable");

            entity.HasOne(d => d.IdTareaNavigation).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.IdTarea)
                .HasConstraintName("FK_Incidencia_Tarea");
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(e => e.IdTarea).HasName("PK__Tarea__EADE90986D7AFEF8");

            entity.ToTable("Tarea");

            entity.Property(e => e.Area).HasMaxLength(100);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("PENDIENTE");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(10)
                .HasDefaultValue("MEDIA");
            entity.Property(e => e.Titulo).HasMaxLength(200);

            entity.HasOne(d => d.IdAsignadoNavigation).WithMany(p => p.TareaIdAsignadoNavigations)
                .HasForeignKey(d => d.IdAsignado)
                .HasConstraintName("FK_Tarea_Asignado");

            entity.HasOne(d => d.IdCreadorNavigation).WithMany(p => p.TareaIdCreadorNavigations)
                .HasForeignKey(d => d.IdCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tarea_Creador");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97BF086835");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Correo, "UQ__Usuario__60695A1940E9B121").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Apellidos).HasMaxLength(150);
            entity.Property(e => e.Correo).HasMaxLength(255);
            entity.Property(e => e.Departamento).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Puesto).HasMaxLength(100);
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
