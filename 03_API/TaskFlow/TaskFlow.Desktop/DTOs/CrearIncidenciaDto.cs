using System;
using System.Collections.Generic;
using System.Text;


namespace TaskFlow.Desktop.DTOs
{
    public class CrearIncidenciaDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Prioridad { get; set; } = "MEDIA";

        public int? IdResponsable { get; set; }
        public int? IdTarea { get; set; }

        public string? RutaFotografia { get; set; }
    }
}

