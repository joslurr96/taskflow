using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.DTOs;
using TaskFlow.Data.Generated.Context;
using TaskFlow.Data.Generated.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace TaskFlow.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly TaskFlowScaffoldDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        TaskFlowScaffoldDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        // Buscar el usuario por correo electrónico
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo == dto.Correo);

        // Comprobar que existe y está activo
        if (usuario == null || !usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        // Verificar la contraseña con el hash almacenado
        var passwordHasher = new PasswordHasher<Usuario>();

        var resultado = passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            dto.Password
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        // Devolver los datos básicos del usuario
        var token = GenerarToken(usuario);

        return Ok(new
        {
            usuario.IdUsuario,
            usuario.Nombre,
            usuario.Apellidos,
            usuario.Correo,
            usuario.Rol,
            Token = token
        });
    }


    private string GenerarToken(Usuario usuario)
    {
        var claims = new[]
        {
        new Claim(
            JwtRegisteredClaimNames.Sub,
            usuario.IdUsuario.ToString()),

        new Claim(
            JwtRegisteredClaimNames.Jti,
            Guid.NewGuid().ToString()),

        new Claim(ClaimTypes.NameIdentifier,
            usuario.IdUsuario.ToString()),

        new Claim(ClaimTypes.Name, usuario.Nombre),

        new Claim(ClaimTypes.Role, usuario.Rol)
    };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpirationMinutes"]!)),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}
