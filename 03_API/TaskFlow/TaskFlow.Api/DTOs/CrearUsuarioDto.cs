using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs;

public class CrearUsuarioDto
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(100)]
    public string? Departamento { get; set; }

    [MaxLength(100)]
    public string? Puesto { get; set; }

    [Required]
    [RegularExpression("^(ADMINISTRADOR|EMPLEADO)$")]
    public string Rol { get; set; } = string.Empty;
}
