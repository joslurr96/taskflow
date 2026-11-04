
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class ActualizarIncidenciaDto
{
    [Required]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    [RegularExpression("BAJA|MEDIA|ALTA")]
    public string Prioridad { get; set; } = "MEDIA";

    [Required]
    [RegularExpression("ABIERTA|EN PROCESO|RESUELTA")]
    public string Estado { get; set; } = "ABIERTA";

    public int? IdResponsable { get; set; }

    public int? IdTarea { get; set; }

    public string? DescripcionResolucion { get; set; }

    public string? RutaFotografia { get; set; }
}
