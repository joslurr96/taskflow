using System;
using System.Collections.Generic;

namespace TaskFlow.Data.Generated.Entities;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Departamento { get; set; }

    public string? Puesto { get; set; }

    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Incidencium> IncidenciumIdCreadorNavigations { get; set; } = new List<Incidencium>();

    public virtual ICollection<Incidencium> IncidenciumIdResponsableNavigations { get; set; } = new List<Incidencium>();

    public virtual ICollection<Tarea> TareaIdAsignadoNavigations { get; set; } = new List<Tarea>();

    public virtual ICollection<Tarea> TareaIdCreadorNavigations { get; set; } = new List<Tarea>();
}
