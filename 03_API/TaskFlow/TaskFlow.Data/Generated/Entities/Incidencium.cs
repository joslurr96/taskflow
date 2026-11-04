using System;
using System.Collections.Generic;

namespace TaskFlow.Data.Generated.Entities;

public partial class Incidencium
{
    public int IdIncidencia { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Prioridad { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public int IdCreador { get; set; }

    public int? IdResponsable { get; set; }

    public int? IdTarea { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? DescripcionResolucion { get; set; }

    public string? RutaFotografia { get; set; }

    public virtual Usuario IdCreadorNavigation { get; set; } = null!;

    public virtual Usuario? IdResponsableNavigation { get; set; }

    public virtual Tarea? IdTareaNavigation { get; set; }
}
