using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class CrearIncidenciaDto
{
    [Required]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [RegularExpression("BAJA|MEDIA|ALTA")]
    public string Prioridad { get; set; } = "MEDIA";

    public int? IdResponsable { get; set; }

    public int? IdTarea { get; set; }

    [StringLength(500)]
    public string? RutaFotografia { get; set; }
}
