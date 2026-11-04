using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class CrearIncidenciaDto
{
    [Required]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    [RegularExpression("BAJA|MEDIA|ALTA")]
    public string Prioridad { get; set; } = "MEDIA";

    [Required]
    public int? IdCreador { get; set; }

    public int? IdResponsable { get; set; }

    public int? IdTarea { get; set; }

    [StringLength(500)]
    public string? RutaFotografia { get; set; }
}