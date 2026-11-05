using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;
using TaskFlow.Api.DTOs;
using TaskFlow.Data.Generated.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/tareas")]
[Authorize(Roles = "ADMINISTRADOR,EMPLEADO")]
public class TareasController : ControllerBase
{
    private readonly TaskFlowScaffoldDbContext _context;

    public TareasController(TaskFlowScaffoldDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> GetTareas()
    {
        // Obtener el rol del usuario autenticado
        var rol = User.FindFirstValue(ClaimTypes.Role);

        // Obtener su identificador desde el JWT
        var idUsuarioTexto = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        // Preparar la consulta sin ejecutarla todavía
        var consulta = _context.Tareas.AsNoTracking();

        // Los empleados solo pueden ver sus tareas asignadas
        if (rol == "EMPLEADO")
        {
            consulta = consulta.Where(
                t => t.IdAsignado == idUsuario);
        }

        // Ejecutar la consulta y devolver los resultados
        var tareas = await consulta
            .Select(t => new
            {
                t.IdTarea,
                t.Titulo,
                t.Descripcion,
                t.Estado,
                t.Prioridad,
                t.FechaCreacion,
                t.IdCreador,
                t.IdAsignado,
                t.Area,
                t.FechaInicioPrevista,
                t.FechaLimite,
                t.FechaFinalizacion
            })
            .ToListAsync();

        return Ok(tareas);
    }




    [HttpGet("{id}")]
    public async Task<IActionResult> GetTarea(int id)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        var consulta = _context.Tareas
            .AsNoTracking()
            .Where(t => t.IdTarea == id);

        // Los empleados solo pueden consultar sus tareas.
        if (rol == "EMPLEADO")
        {
            consulta = consulta.Where(t => t.IdAsignado == idUsuario);
        }

        var tarea = await consulta
            .Select(t => new
            {
                t.IdTarea,
                t.Titulo,
                t.Descripcion,
                t.Estado,
                t.Prioridad,
                t.FechaCreacion,
                t.IdCreador,
                t.IdAsignado,
                t.Area,
                t.FechaInicioPrevista,
                t.FechaLimite,
                t.FechaFinalizacion
            })
            .FirstOrDefaultAsync();

        if (tarea == null)
        {
            return NotFound();
        }

        return Ok(tarea);
    }



    [Authorize(Roles = "ADMINISTRADOR")]
    [HttpPost]
    public async Task<IActionResult> CrearTarea(CrearTareaDto dto)
    {
        // 1. Comprobar que el creador existe y está activo
        bool creadorValido = await _context.Usuarios
            .AnyAsync(u => u.IdUsuario == dto.IdCreador && u.Activo);

        if (!creadorValido)
        {
            return BadRequest("El usuario creador no existe o está desactivado.");
        }

        // 2. Comprobar el usuario asignado, si existe
        if (dto.IdAsignado.HasValue)
        {
            bool asignadoValido = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdAsignado.Value
                            && u.Activo
                            && u.Rol == "EMPLEADO");

            if (!asignadoValido)
            {
                return BadRequest(
                    "El usuario asignado debe existir, estar activo y ser EMPLEADO.");
            }
        }

        // 3. Comprobar que las fechas sean coherentes
        if (dto.FechaInicioPrevista.HasValue &&
            dto.FechaLimite.HasValue &&
            dto.FechaLimite.Value < dto.FechaInicioPrevista.Value)
        {
            return BadRequest(
                "La fecha límite no puede ser anterior a la fecha de inicio.");
        }

        // 4. Crear la entidad Tarea
        var tarea = new Tarea
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Estado = dto.Estado,
            Prioridad = dto.Prioridad,
            IdCreador = dto.IdCreador,
            IdAsignado = dto.IdAsignado,
            Area = dto.Area,
            FechaInicioPrevista = dto.FechaInicioPrevista,
            FechaLimite = dto.FechaLimite
        };

        // 5. Guardar en SQL Server
        _context.Tareas.Add(tarea);
        await _context.SaveChangesAsync();

        // 6. Devolver HTTP 201 Created
        return CreatedAtAction(
            nameof(GetTarea),
            new { id = tarea.IdTarea },
            new
            {
                tarea.IdTarea,
                tarea.Titulo,
                tarea.Estado,
                tarea.Prioridad,
                tarea.IdCreador,
                tarea.IdAsignado
            }
        );
    }

    [Authorize(Roles = "ADMINISTRADOR")]
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarTarea(
        int id, ActualizarTareaDto dto)
    {
        // 1. Buscar la tarea
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
        {
            return NotFound("La tarea no existe.");
        }

        // 2. Comprobar el empleado asignado
        if (dto.IdAsignado.HasValue)
        {
            bool asignadoValido = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdAsignado.Value
                            && u.Activo
                            && u.Rol == "EMPLEADO");

            if (!asignadoValido)
            {
                return BadRequest(
                    "El usuario asignado debe existir, estar activo y ser EMPLEADO.");
            }
        }

        // 3. Validar las fechas
        if (dto.FechaInicioPrevista.HasValue &&
            dto.FechaLimite.HasValue &&
            dto.FechaLimite.Value < dto.FechaInicioPrevista.Value)
        {
            return BadRequest(
                "La fecha límite no puede ser anterior a la fecha de inicio.");
        }

        // 4. Gestionar la fecha de finalización
        if (dto.Estado == "COMPLETADA")
        {
            if (tarea.Estado != "COMPLETADA")
            {
                tarea.FechaFinalizacion = DateTime.Now;
            }
        }
        else
        {
            tarea.FechaFinalizacion = null;
        }

        // 5. Actualizar los datos
        tarea.Titulo = dto.Titulo;
        tarea.Descripcion = dto.Descripcion;
        tarea.Estado = dto.Estado;
        tarea.Prioridad = dto.Prioridad;
        tarea.IdAsignado = dto.IdAsignado;
        tarea.Area = dto.Area;
        tarea.FechaInicioPrevista = dto.FechaInicioPrevista;
        tarea.FechaLimite = dto.FechaLimite;

        // 6. Guardar los cambios
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "ADMINISTRADOR")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarTarea(int id)
    {
        // 1. Buscar la tarea
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
        {
            return NotFound("La tarea no existe.");
        }

        // 2. Comprobar si tiene incidencias asociadas
        bool tieneIncidencias = await _context.Incidencia
            .AnyAsync(i => i.IdTarea == id);

        if (tieneIncidencias)
        {
            return Conflict(
                "No se puede eliminar la tarea porque tiene incidencias asociadas.");
        }

        // 3. Eliminar la tarea
        _context.Tareas.Remove(tarea);

        // 4. Guardar los cambios en SQL Server
        await _context.SaveChangesAsync();

        return NoContent();
    }


    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> ActualizarEstado(
        int id,
        ActualizarEstadoTareaDto dto)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        // Validar el estado recibido.
        var estado = dto.Estado?.Trim().ToUpperInvariant();

        if (estado != "PENDIENTE" &&
            estado != "EN PROGRESO" &&
            estado != "COMPLETADA")
        {
            return BadRequest(new
            {
                mensaje = "El estado debe ser PENDIENTE, EN PROGRESO o COMPLETADA."
            });
        }

        // Buscar la tarea.
        var tarea = await _context.Tareas
            .FirstOrDefaultAsync(t => t.IdTarea == id);

        if (tarea == null)
        {
            return NotFound();
        }

        // Comprobar que el empleado tiene asignada la tarea.
        if (rol == "EMPLEADO" && tarea.IdAsignado != idUsuario)
        {
            return NotFound();
        }

        // Actualizar únicamente el estado.
        tarea.Estado = estado;

        // Registrar la fecha de finalización.
        if (estado == "COMPLETADA")
        {
            tarea.FechaFinalizacion = DateTime.Now;
        }
        else
        {
            tarea.FechaFinalizacion = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            tarea.IdTarea,
            tarea.Estado,
            tarea.FechaFinalizacion
        });
    }




}
