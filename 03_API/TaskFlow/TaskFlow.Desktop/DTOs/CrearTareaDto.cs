using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Desktop.DTOs
{
    public class CrearTareaDto
    {
        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string Estado { get; set; } = "PENDIENTE";

        public string Prioridad { get; set; } = "MEDIA";

        public int IdCreador { get; set; }

        public int? IdAsignado { get; set; }

        public string Area { get; set; } = string.Empty;

        public DateOnly? FechaInicioPrevista { get; set; }
        public DateOnly? FechaLimite { get; set; }
    }
}
