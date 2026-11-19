using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskFlow.Api.DTOs;

public class SubirFotografiaDto
{
    [Required]
    public IFormFile Fotografia { get; set; } = null!;
}
