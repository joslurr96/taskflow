using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class ActualizarTareaDto
{
    [Required]
    [MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    [RegularExpression("^(PENDIENTE|EN PROGRESO|COMPLETADA)$")]
    public string Estado { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(BAJA|MEDIA|ALTA)$")]
    public string Prioridad { get; set; } = string.Empty;

    public int? IdAsignado { get; set; }

    [MaxLength(100)]
    public string? Area { get; set; }

    public DateOnly? FechaInicioPrevista { get; set; }

    public DateOnly? FechaLimite { get; set; }
}
