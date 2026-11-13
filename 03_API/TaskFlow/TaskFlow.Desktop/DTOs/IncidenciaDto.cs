using System;
using System.Collections.Generic;
using System.Text;


namespace TaskFlow.Desktop.DTOs
{
    public class IncidenciaDto
    {
        public int IdIncidencia { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Prioridad { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public int IdCreador { get; set; }

        public int? IdResponsable { get; set; }

        public int? IdTarea { get; set; }

        public string? DescripcionResolucion { get; set; }

        public DateTime? FechaResolucion { get; set; }

        public string? RutaFotografia { get; set; }

        // Propiedades para mostrar nombres en la tabla
        public string Creador { get; set; } = string.Empty;

        public string Responsable { get; set; } = "Sin asignar";
    }
}
