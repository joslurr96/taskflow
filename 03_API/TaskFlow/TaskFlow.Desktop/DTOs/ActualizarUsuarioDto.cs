using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Desktop.DTOs
{
    public class ActualizarUsuarioDto
    {
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string Correo { get; set; } = "";

        public string? Telefono { get; set; }
        public string? Departamento { get; set; }
        public string? Puesto { get; set; }

        public string Rol { get; set; } = "EMPLEADO";
        public bool Activo { get; set; } = true;
    }
}