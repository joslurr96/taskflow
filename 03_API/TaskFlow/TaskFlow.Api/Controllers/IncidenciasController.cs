using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;
using TaskFlow.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/incidencias")]
[Authorize(Roles = "ADMINISTRADOR,EMPLEADO")]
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
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        var consulta = _context.Incidencia.AsNoTracking();

        // Los empleados solo ven incidencias creadas
        // por ellos o asignadas a ellos.
        if (rol == "EMPLEADO")
        {
            consulta = consulta.Where(i =>
                i.IdCreador == idUsuario ||
                i.IdResponsable == idUsuario);
        }

        var incidencias = await consulta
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
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        var consulta = _context.Incidencia
            .AsNoTracking()
            .Where(i => i.IdIncidencia == id);

        // Los empleados solo pueden consultar incidencias
        // que hayan creado o tengan asignadas.
        if (rol == "EMPLEADO")
        {
            consulta = consulta.Where(i =>
                i.IdCreador == idUsuario ||
                i.IdResponsable == idUsuario);
        }

        var incidencia = await consulta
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
        {
            return NotFound();
        }

        return Ok(incidencia);
    }


    [HttpPost]
    public async Task<IActionResult> CrearIncidencia(
    [FromBody] CrearIncidenciaDto dto)
    {

        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
        {
            return Unauthorized();
        }

        // Comprobar que existe el usuario creador
        bool creadorExiste = await _context.Usuarios
            .AnyAsync(u => u.IdUsuario == idUsuario && u.Activo);

        if (!creadorExiste)
            return BadRequest("El usuario creador no existe o está inactivo.");


        var rol = User.FindFirstValue(ClaimTypes.Role);

        // Los empleados no pueden asignar responsables.
        if (rol == "EMPLEADO" && dto.IdResponsable.HasValue)
        {
            return Forbid();
        }


        // Comprobar el responsable, si se ha indicado
        if (dto.IdResponsable.HasValue)
        {
            bool responsableExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdResponsable.Value && u.Activo);

            if (!responsableExiste)
                return BadRequest("El usuario responsable no existe o está inactivo.");
        }

        // Comprobar que la tarea existe y que el empleado
        // tiene permiso para asociarla a la incidencia.
        if (dto.IdTarea.HasValue)
        {
            var tarea = await _context.Tareas
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdTarea == dto.IdTarea.Value);

            if (tarea == null)
            {
                return BadRequest("La tarea relacionada no existe.");
            }

            // Un empleado solo puede asociar sus propias tareas.
            if (rol == "EMPLEADO" && tarea.IdAsignado != idUsuario)
            {
                return Forbid();
            }
        }

        // Crear la incidencia
        var incidencia = new TaskFlow.Data.Generated.Entities.Incidencium
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Prioridad = dto.Prioridad,
            Estado = "ABIERTA",
            FechaCreacion = DateTime.Now,
            IdCreador = idUsuario,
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

    [Authorize(Roles = "ADMINISTRADOR")]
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



    [HttpPatch("{id}/resolver")]
    public async Task<IActionResult> ResolverIncidencia(
        int id, [FromBody] ResolverIncidenciaDto dto)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            return Unauthorized();

        var incidencia = await _context.Incidencia.FindAsync(id);

        if (incidencia == null)
            return NotFound("La incidencia no existe.");

        // Permisos para resolver incidencias:
        // 1. El administrador puede resolver cualquier incidencia.
        // 2. El empleado responsable puede resolver las asignadas a él.
        // 3. El empleado creador puede resolver las suyas
        //    siempre que no tengan otro responsable asignado.

        bool esAdministrador = rol == "ADMINISTRADOR";

        bool esResponsable = incidencia.IdResponsable == idUsuario;

        bool esCreadorSinResponsable =
            incidencia.IdCreador == idUsuario &&
            incidencia.IdResponsable == null;

        if (!esAdministrador &&
            !esResponsable &&
            !esCreadorSinResponsable)
        {
            return NotFound();
        }

        // Comprobar que se ha indicado una resolución.
        if (string.IsNullOrWhiteSpace(dto.DescripcionResolucion))
        {
            return BadRequest(
                "Debes indicar cómo se ha resuelto la incidencia.");
        }

        // Actualizar la incidencia.
        incidencia.Estado = "RESUELTA";
        incidencia.DescripcionResolucion =
            dto.DescripcionResolucion.Trim();
        incidencia.FechaResolucion = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            incidencia.IdIncidencia,
            incidencia.Estado,
            incidencia.DescripcionResolucion,
            incidencia.FechaResolucion
        });
    }


    // ASOCIAR, CAMBIAR O QUITAR LA TAREA RELACIONADA
    [HttpPatch("{id}/tarea")]
    public async Task<IActionResult> ActualizarTareaRelacionada(
        int id, [FromBody] ActualizarTareaIncidenciaDto dto)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            return Unauthorized();

        var incidencia = await _context.Incidencia.FindAsync(id);

        if (incidencia == null)
            return NotFound("La incidencia no existe.");

        bool esAdministrador = rol == "ADMINISTRADOR";
        bool esResponsable = incidencia.IdResponsable == idUsuario;
        bool esCreadorSinResponsable =
            incidencia.IdCreador == idUsuario &&
            incidencia.IdResponsable == null;

        if (!esAdministrador && !esResponsable && !esCreadorSinResponsable)
            return NotFound();

        if (incidencia.Estado == "RESUELTA")
            return Conflict("No se puede cambiar la tarea de una incidencia resuelta.");

        if (dto.IdTarea.HasValue)
        {
            var tarea = await _context.Tareas
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdTarea == dto.IdTarea.Value);

            if (tarea == null)
                return BadRequest("La tarea relacionada no existe.");

            if (!esAdministrador && tarea.IdAsignado != idUsuario)
                return Forbid();
        }

        // null elimina la asociación sin borrar la incidencia.
        incidencia.IdTarea = dto.IdTarea;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            incidencia.IdIncidencia,
            incidencia.IdTarea
        });
    }


    [Authorize(Roles = "ADMINISTRADOR")]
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


    // SUBIR FOTOGRAFÍA A UNA INCIDENCIA
    [HttpPost("{id}/fotografia")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024 + 1024 * 1024)]
    public async Task<IActionResult> SubirFotografia(
     [FromRoute] int id,
     [FromForm] SubirFotografiaDto dto)

    {
        var fotografia = dto.Fotografia;
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            return Unauthorized();

        var incidencia = await _context.Incidencia.FindAsync(id);

        if (incidencia == null)
            return NotFound("La incidencia no existe.");

        // Comprobar permisos
        if (rol != "ADMINISTRADOR" &&
            incidencia.IdCreador != idUsuario &&
            incidencia.IdResponsable != idUsuario)
        {
            return NotFound();
        }

        if (fotografia == null || fotografia.Length == 0)
            return BadRequest("Debes seleccionar una fotografía.");

        const long tamanoMaximo = 5 * 1024 * 1024;

        if (fotografia.Length > tamanoMaximo)
            return BadRequest(
                "La fotografía no puede superar los 5 MB.");

        // Validar el contenido real de la imagen.
        // No confiar en la extensión ni en el Content-Type enviado.
        var firma = new byte[12];

        await using (var stream = fotografia.OpenReadStream())
        {
            var leidos = await stream.ReadAsync(firma.AsMemory());
            if (leidos < 12)
                return BadRequest("El archivo no es una imagen válida.");
        }

        bool esJpeg =
            firma[0] == 0xFF &&
            firma[1] == 0xD8 &&
            firma[2] == 0xFF;

        bool esPng =
            firma[0] == 0x89 &&
            firma[1] == 0x50 &&
            firma[2] == 0x4E &&
            firma[3] == 0x47 &&
            firma[4] == 0x0D &&
            firma[5] == 0x0A &&
            firma[6] == 0x1A &&
            firma[7] == 0x0A;

        bool esWebp =
            firma[0] == 0x52 &&
            firma[1] == 0x49 &&
            firma[2] == 0x46 &&
            firma[3] == 0x46 &&
            firma[8] == 0x57 &&
            firma[9] == 0x45 &&
            firma[10] == 0x42 &&
            firma[11] == 0x50;

        if (!esJpeg && !esPng && !esWebp)
            return BadRequest(
                "Solo se permiten imágenes JPEG, PNG o WebP.");

        string extension = esJpeg
            ? ".jpg"
            : esPng
                ? ".png"
                : ".webp";

        // Nombre generado por el servidor
        string nombreArchivo =
            $"{Guid.NewGuid():N}{extension}";

        string carpeta = Path.Combine(
            Directory.GetCurrentDirectory(),
            "FotografiasIncidencias"
        );

        Directory.CreateDirectory(carpeta);

        string rutaCompleta =
            Path.Combine(carpeta, nombreArchivo);

        // Guardar fotografía
        await using (var stream = new FileStream(
            rutaCompleta,
            FileMode.CreateNew))
        {
            await fotografia.CopyToAsync(stream);
        }

        // Conservar la ruta anterior para eliminarla
        // solamente después de actualizar la base de datos.
        string? rutaAnterior = incidencia.RutaFotografia;

        // Guardamos solo el nombre del archivo.
        incidencia.RutaFotografia = nombreArchivo;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Evitar archivos huérfanos si falla SQL Server.
            System.IO.File.Delete(rutaCompleta);
            throw;
        }

        // Eliminar fotografía anterior, si existía.
        if (!string.IsNullOrWhiteSpace(rutaAnterior))
        {
            string nombreAnterior =
                Path.GetFileName(rutaAnterior);

            string archivoAnterior =
                Path.Combine(carpeta, nombreAnterior);

            if (System.IO.File.Exists(archivoAnterior))
            {
                System.IO.File.Delete(archivoAnterior);
            }
        }

        return Ok(new
        {
            mensaje = "Fotografía guardada correctamente.",
            incidencia.IdIncidencia,
            incidencia.RutaFotografia
        });
    }


    // CONSULTAR FOTOGRAFÍA DE UNA INCIDENCIA
    [HttpGet("{id}/fotografia")]
    public async Task<IActionResult> ObtenerFotografia(int id)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var idUsuarioTexto =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            return Unauthorized();

        var incidencia = await _context.Incidencia
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.IdIncidencia == id);

        if (incidencia == null)
            return NotFound();

        // Solo usuarios autorizados
        if (rol != "ADMINISTRADOR" &&
            incidencia.IdCreador != idUsuario &&
            incidencia.IdResponsable != idUsuario)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(
            incidencia.RutaFotografia))
        {
            return NotFound(
                "Esta incidencia no tiene fotografía.");
        }

        string carpeta = Path.Combine(
            Directory.GetCurrentDirectory(),
            "FotografiasIncidencias"
        );

        string nombreArchivo =
            Path.GetFileName(incidencia.RutaFotografia);

        string rutaCompleta =
            Path.Combine(carpeta, nombreArchivo);

        if (!System.IO.File.Exists(rutaCompleta))
            return NotFound(
                "No se ha encontrado el archivo.");

        string extension =
            Path.GetExtension(nombreArchivo).ToLowerInvariant();

        string tipoContenido = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

        return PhysicalFile(
            rutaCompleta,
            tipoContenido
        );
    }



}
// DTO específico para actualizar únicamente la tarea relacionada.
// Se mantiene aquí para no necesitar otro archivo en la API.
public class ActualizarTareaIncidenciaDto
{
    public int? IdTarea { get; set; }
}