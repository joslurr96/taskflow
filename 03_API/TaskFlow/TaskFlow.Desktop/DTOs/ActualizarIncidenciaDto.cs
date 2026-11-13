using System;
using System.Collections.Generic;
using System.Text;


namespace TaskFlow.Desktop.DTOs
{
    public class ActualizarIncidenciaDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Prioridad { get; set; } = "MEDIA";
        public string Estado { get; set; } = "ABIERTA";

        public int? IdResponsable { get; set; }
        public int? IdTarea { get; set; }

        public string? DescripcionResolucion { get; set; }
        public string? RutaFotografia { get; set; }
    }
}
