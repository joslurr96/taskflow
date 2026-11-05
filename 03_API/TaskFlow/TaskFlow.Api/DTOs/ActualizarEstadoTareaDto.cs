
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class ActualizarEstadoTareaDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = string.Empty;
}
