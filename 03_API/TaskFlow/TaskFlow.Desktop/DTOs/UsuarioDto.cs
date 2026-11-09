using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Desktop.DTOs
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string Correo { get; set; } = "";
        public string? Telefono { get; set; }
        public string? Departamento { get; set; }
        public string? Puesto { get; set; }
        public string Rol { get; set; } = "";
        public bool Activo { get; set; }
    }
}