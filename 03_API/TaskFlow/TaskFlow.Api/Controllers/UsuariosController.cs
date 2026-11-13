using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;
using TaskFlow.Data.Generated.Entities;
using TaskFlow.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "ADMINISTRADOR")]
public class UsuariosController : ControllerBase
{
    private readonly TaskFlowScaffoldDbContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();
    public UsuariosController(TaskFlowScaffoldDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsuarios()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Select(u => new
            {
                u.IdUsuario,
                u.Nombre,
                u.Apellidos,
                u.Correo,
                u.Telefono,
                u.Departamento,
                u.Puesto,
                u.Rol,
                u.Activo
            })
            .ToListAsync();

        return Ok(usuarios);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.IdUsuario == id)
            .Select(u => new
            {
                u.IdUsuario,
                u.Nombre,
                u.Apellidos,
                u.Correo,
                u.Telefono,
                u.Departamento,
                u.Puesto,
                u.Rol,
                u.Activo
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
        {
            return NotFound();
        }

        return Ok(usuario);
    }


    [HttpPost]
    public async Task<IActionResult> CrearUsuario(CrearUsuarioDto dto)
    {
        // 1. Comprobar si ya existe el correo
        bool correoExiste = await _context.Usuarios
            .AnyAsync(u => u.Correo == dto.Correo);

        if (correoExiste)
        {
            return Conflict("Ya existe un usuario con ese correo.");
        }

        // 2. Crear el usuario
        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Correo = dto.Correo,
            Telefono = dto.Telefono,
            Departamento = dto.Departamento,
            Puesto = dto.Puesto,
            Rol = dto.Rol,
            Activo = true
        };

        // 3. Generar el hash de la contraseña
        usuario.PasswordHash =
            _passwordHasher.HashPassword(usuario, dto.Password);

        // 4. Guardar el usuario en SQL Server
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        // 5. Devolver una respuesta HTTP 201 Created
        return CreatedAtAction(
            nameof(GetUsuario),
            new { id = usuario.IdUsuario },
            new
            {
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Apellidos,
                usuario.Correo,
                usuario.Rol,
                usuario.Activo
            }
        );
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarUsuario(
        int id, ActualizarUsuarioDto dto)
    {
        // 1. Buscar el usuario que queremos modificar
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
        {
            return NotFound("El usuario no existe.");
        }

        // 2. Impedir que un administrador se desactive a sí mismo
        string? idToken = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!dto.Activo &&
            int.TryParse(idToken, out int idAdministrador) &&
            idAdministrador == id)
        {
            return Conflict("No puedes desactivar tu propio usuario.");
        }

        // 3.Impedir que el sistema se quede sin administradores activos
        if (usuario.Rol == "ADMINISTRADOR" && usuario.Activo &&
            (!dto.Activo || dto.Rol != "ADMINISTRADOR"))
        {
            int administradoresActivos = await _context.Usuarios
                .CountAsync(u => u.Rol == "ADMINISTRADOR" && u.Activo);

            if (administradoresActivos <= 1)
            {
                return Conflict(
                    "Debe existir al menos un administrador activo.");
            }
        }

        // 4. Comprobar que el correo no pertenece a otro usuario
        bool correoExiste = await _context.Usuarios
            .AnyAsync(u => u.Correo == dto.Correo
                        && u.IdUsuario != id);

        if (correoExiste)
        {
            return Conflict("El correo ya pertenece a otro usuario.");
        }

        // 5. Actualizar las propiedades
        usuario.Nombre = dto.Nombre;
        usuario.Apellidos = dto.Apellidos;
        usuario.Correo = dto.Correo;
        usuario.Telefono = dto.Telefono;
        usuario.Departamento = dto.Departamento;
        usuario.Puesto = dto.Puesto;
        usuario.Rol = dto.Rol;
        usuario.Activo = dto.Activo;

        // 6. Guardar los cambios en SQL Server
        await _context.SaveChangesAsync();

        // 7. Devolver HTTP 204 No Content
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        // 1. Buscar el usuario
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
        {
            return NotFound("El usuario no existe.");
        }

        // 2. Impedir que un administrador se desactive a sí mismo
        string? idToken = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(idToken, out int idAdministrador) &&
            idAdministrador == id)
        {
            return Conflict("No puedes desactivar tu propio usuario.");
        }

        // 3. Comprobar si ya está desactivado
        if (!usuario.Activo)
        {
            return Conflict("El usuario ya está desactivado.");
        }

        // 4.Impedir desactivar al último administrador activo
        if (usuario.Rol == "ADMINISTRADOR")
        {
            int administradoresActivos = await _context.Usuarios
                .CountAsync(u => u.Rol == "ADMINISTRADOR" && u.Activo);

            if (administradoresActivos <= 1)
            {
                return Conflict(
                    "Debe existir al menos un administrador activo.");
            }
        }

        // 5. Realizar la baja lógica
        usuario.Activo = false;

        // 6. Guardar los cambios
        await _context.SaveChangesAsync();

        // 7. Devolver HTTP 204
        return NoContent();
    }




}
