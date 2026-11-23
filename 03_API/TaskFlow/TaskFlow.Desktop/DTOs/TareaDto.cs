using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Desktop.DTOs
{
    public class TareaDto
    {
        public int IdTarea { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string Estado { get; set; } = string.Empty;

        public string Prioridad { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public int IdCreador { get; set; }

        public int? IdAsignado { get; set; }

        public string Area { get; set; } = string.Empty;

        public DateTime? FechaInicioPrevista { get; set; }

        public DateTime? FechaLimite { get; set; }

        public DateTime? FechaFinalizacion { get; set; }
        public string EmpleadoAsignado { get; set; } = "Sin asignar";

        // Número de incidencias asociadas a esta tarea.
        public int NumeroIncidencias { get; set; }

    }
}