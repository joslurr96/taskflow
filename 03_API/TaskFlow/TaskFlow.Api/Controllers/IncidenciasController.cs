using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;
using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/incidencias")]
public class IncidenciasController : ControllerBase
{
    private readonly TaskFlowScaffoldDbContext _context;

    public IncidenciasController(TaskFlowScaffoldDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetIncidencias()
    {
        var incidencias = await _context.Incidencia
            .AsNoTracking()
            .Select(i => new
            {
                i.IdIncidencia,
                i.Titulo,
                i.Descripcion,
                i.Prioridad,
                i.Estado,
                i.FechaCreacion,
                i.IdCreador,
                i.IdResponsable,
                i.IdTarea,
                i.FechaResolucion,
                i.DescripcionResolucion,
                i.RutaFotografia
            })
            .ToListAsync();

        return Ok(incidencias);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetIncidencia(int id)
    {
        var incidencia = await _context.Incidencia
            .AsNoTracking()
            .Where(i => i.IdIncidencia == id)
            .Select(i => new
            {
                i.IdIncidencia,
                i.Titulo,
                i.Descripcion,
                i.Prioridad,
                i.Estado,
                i.FechaCreacion,
                i.IdCreador,
                i.IdResponsable,
                i.IdTarea,
                i.FechaResolucion,
                i.DescripcionResolucion,
                i.RutaFotografia
            })
            .FirstOrDefaultAsync();

        if (incidencia == null)
            return NotFound();

        return Ok(incidencia);
    }

    [HttpPost]
    public async Task<IActionResult> CrearIncidencia(
    [FromBody] CrearIncidenciaDto dto)
    {
        // Comprobar que existe el usuario creador
        bool creadorExiste = await _context.Usuarios
            .AnyAsync(u => u.IdUsuario == dto.IdCreador && u.Activo);

        if (!creadorExiste)
            return BadRequest("El usuario creador no existe o está inactivo.");

        // Comprobar el responsable, si se ha indicado
        if (dto.IdResponsable.HasValue)
        {
            bool responsableExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdResponsable.Value && u.Activo);

            if (!responsableExiste)
                return BadRequest("El usuario responsable no existe o está inactivo.");
        }

        // Comprobar la tarea relacionada, si se ha indicado
        if (dto.IdTarea.HasValue)
        {
            bool tareaExiste = await _context.Tareas
                .AnyAsync(t => t.IdTarea == dto.IdTarea.Value);

            if (!tareaExiste)
                return BadRequest("La tarea relacionada no existe.");
        }

        // Crear la incidencia
        var incidencia = new TaskFlow.Data.Generated.Entities.Incidencium
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Prioridad = dto.Prioridad,
            Estado = "ABIERTA",
            FechaCreacion = DateTime.Now,
            IdCreador = dto.IdCreador!.Value,
            IdResponsable = dto.IdResponsable,
            IdTarea = dto.IdTarea,
            RutaFotografia = dto.RutaFotografia
        };

        // Guardar en SQL Server
        _context.Incidencia.Add(incidencia);
        await _context.SaveChangesAsync();

        // Devolver la incidencia creada
        return CreatedAtAction(
            nameof(GetIncidencia),
            new { id = incidencia.IdIncidencia },
            new
            {
                incidencia.IdIncidencia,
                incidencia.Titulo,
                incidencia.Estado,
                incidencia.Prioridad,
                incidencia.IdCreador,
                incidencia.IdResponsable,
                incidencia.IdTarea
            });
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarIncidencia(
        int id, [FromBody] ActualizarIncidenciaDto dto)
    {
        var incidencia = await _context.Incidencia.FindAsync(id);

        if (incidencia == null)
            return NotFound("La incidencia no existe.");

        if (dto.Estado == "RESUELTA" &&
            string.IsNullOrWhiteSpace(dto.DescripcionResolucion))
        {
            return BadRequest(
                "Para resolver una incidencia debes indicar una descripción de resolución.");
        }

        if (dto.IdResponsable.HasValue &&
            !await _context.Usuarios.AnyAsync(
                u => u.IdUsuario == dto.IdResponsable.Value))
        {
            return BadRequest("El responsable indicado no existe.");
        }

        if (dto.IdTarea.HasValue &&
            !await _context.Tareas.AnyAsync(
                t => t.IdTarea == dto.IdTarea.Value))
        {
            return BadRequest("La tarea indicada no existe.");
        }

        incidencia.Titulo = dto.Titulo;
        incidencia.Descripcion = dto.Descripcion;
        incidencia.Prioridad = dto.Prioridad;
        incidencia.Estado = dto.Estado;
        incidencia.IdResponsable = dto.IdResponsable;
        incidencia.IdTarea = dto.IdTarea;
        incidencia.RutaFotografia = dto.RutaFotografia;

        if (dto.Estado == "RESUELTA")
        {
            incidencia.DescripcionResolucion =
                dto.DescripcionResolucion;

            incidencia.FechaResolucion ??= DateTime.Now;
        }
        else
        {
            incidencia.DescripcionResolucion = null;
            incidencia.FechaResolucion = null;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarIncidencia(int id)
    {
        var incidencia = await _context.Incidencia.FindAsync(id);

        if (incidencia == null)
            return NotFound("La incidencia no existe.");

        _context.Incidencia.Remove(incidencia);

        await _context.SaveChangesAsync();

        return NoContent();
    }


}