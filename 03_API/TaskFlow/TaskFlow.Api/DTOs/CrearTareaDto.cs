using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class CrearTareaDto
{
    [Required]
    [MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    [RegularExpression("^(PENDIENTE|EN PROGRESO|COMPLETADA)$")]
    public string Estado { get; set; } = "PENDIENTE";

    [Required]
    [RegularExpression("^(BAJA|MEDIA|ALTA)$")]
    public string Prioridad { get; set; } = "MEDIA";

    [Range(1, int.MaxValue)]
    public int IdCreador { get; set; }

    public int? IdAsignado { get; set; }

    [MaxLength(100)]
    public string? Area { get; set; }

    public DateOnly? FechaInicioPrevista { get; set; }

    public DateOnly? FechaLimite { get; set; }
}
