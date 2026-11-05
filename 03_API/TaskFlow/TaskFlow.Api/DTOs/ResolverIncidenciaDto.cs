using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class ResolverIncidenciaDto
{
    [Required]
    [StringLength(2000)]
    public string DescripcionResolucion { get; set; } = string.Empty;
}
