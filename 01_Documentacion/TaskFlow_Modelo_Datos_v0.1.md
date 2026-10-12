# TaskFlow — Modelo de datos v0.1

**Estado:** borrador conceptual validado para comenzar el diagrama entidad-relación.  
**Alcance:** usuarios, tareas e incidencias; sin gestión de proyectos en v1.

## Entidades

### USUARIO

|Campo|Obligatorio|Observaciones|
|-|-|-|
|id|Sí|Identificador único (PK)|
|nombre|Sí||
|apellidos|Sí||
|correo|Sí|Único; utilizado para iniciar sesión|
|passwordHash|Sí|Nunca almacenar contraseñas en texto plano|
|telefono|No||
|departamento|No|Texto opcional en v1|
|puesto|No||
|rol|Sí|ADMINISTRADOR / EMPLEADO|
|activo|Sí|Permite desactivar sin eliminar historial|

### TAREA

|Campo|Obligatorio|Observaciones|
|-|-|-|
|id|Sí|PK|
|titulo|Sí||
|descripcion|Sí||
|estado|Sí|PENDIENTE / EN\_PROGRESO / COMPLETADA|
|prioridad|Sí|BAJA / MEDIA / ALTA|
|area|No|Texto opcional|
|fechaCreacion|Sí||
|fechaInicioPrevista|No|No confundir con inicio real|
|fechaLimite|No||
|fechaFinalizacion|No|Se borra si se reabre, sin historial de cambios en v1|
|usuarioCreadorId|Sí|FK a USUARIO.id|
|usuarioAsignadoId|No|FK a USUARIO.id; una persona responsable como máximo|

### INCIDENCIA

|Campo|Obligatorio|Observaciones|
|-|-|-|
|id|Sí|PK|
|titulo|Sí||
|descripcion|Sí||
|prioridad|Sí|BAJA / MEDIA / ALTA|
|estado|Sí|ABIERTA / EN\_PROCESO / RESUELTA|
|fechaCreacion|Sí||
|fechaResolucion|No|Se borra si se reabre|
|descripcionResolucion|Condicional|Obligatoria al resolver; conservar texto al reabrir o revisar en diseño detallado|
|usuarioCreadorId|Sí|FK a USUARIO.id|
|usuarioAsignadoId|No|FK a USUARIO.id|
|tareaId|No|FK a TAREA.id; incidencias independientes permitidas|
|fotoRuta|No|Una imagen opcional; referencia a archivo gestionado por servidor|

## Relaciones

* USUARIO (1) → (0..N) TAREA como creador; cada TAREA tiene exactamente un creador.
* USUARIO (1) → (0..N) TAREA como asignado; cada TAREA tiene cero o un asignado.
* USUARIO (1) → (0..N) INCIDENCIA como creador; cada INCIDENCIA tiene exactamente un creador.
* USUARIO (1) → (0..N) INCIDENCIA como asignado; cada INCIDENCIA tiene cero o un asignado.
* TAREA (1) → (0..N) INCIDENCIA; cada INCIDENCIA puede asociarse a cero o una tarea.

## Reglas funcionales acordadas

* Solo administradores crean y asignan tareas.
* El empleado asignado avanza PENDIENTE → EN\_PROGRESO → COMPLETADA.
* El administrador puede reabrir una tarea COMPLETADA devolviéndola a EN\_PROGRESO.
* Un empleado activo puede comunicar incidencias.
* El administrador asigna responsables de incidencias.
* El empleado asignado avanza ABIERTA → EN\_PROCESO → RESUELTA; para resolver debe describir la solución.
* El administrador puede reabrir una incidencia RESUELTA devolviéndola a EN\_PROCESO.
* Las comprobaciones de permisos y estados se aplicarán en la API.
* Departamento y área son textos opcionales en v1.
* Una fotografía opcional por incidencia.

## Pendiente antes del SQL definitivo

* Decidir política de eliminación o cancelación de tareas e incidencias.
* Definir reglas de validación de fechas, longitudes y cambios de asignación.
* Precisar almacenamiento de fotografías y seguridad de acceso.
* Revisar la conservación de la descripción de resolución al reabrir incidencias.
* Concretar tipos SQL, índices, claves y restricciones.

## Herramientas

* Diagramación: https://app.diagrams.net/ (guardar el archivo editable `.drawio` en `06\_Diagramas`).
* Implementación posterior: SQL Server y SQL Server Management Studio.

