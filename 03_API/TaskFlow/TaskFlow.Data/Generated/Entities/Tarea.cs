using System;
using System.Collections.Generic;

namespace TaskFlow.Data.Generated.Entities;

public partial class Tarea
{
    public int IdTarea { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Estado { get; set; } = null!;

    public string Prioridad { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public int IdCreador { get; set; }

    public int? IdAsignado { get; set; }

    public string? Area { get; set; }

    public DateOnly? FechaInicioPrevista { get; set; }

    public DateOnly? FechaLimite { get; set; }

    public DateTime? FechaFinalizacion { get; set; }

    public virtual Usuario? IdAsignadoNavigation { get; set; }

    public virtual Usuario IdCreadorNavigation { get; set; } = null!;

    public virtual ICollection<Incidencium> Incidencia { get; set; } = new List<Incidencium>();
}
