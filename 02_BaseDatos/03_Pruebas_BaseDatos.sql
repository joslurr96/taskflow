-- =====================================================
-- TASKFLOW - PRUEBAS DE BASE DE DATOS
-- =====================================================
-- Objetivo:
-- Verificar inserciones, relaciones y restricciones.
--
-- IMPORTANTE:
-- Ejecutar únicamente sobre una base de datos de pruebas.
--
-- Algunas instrucciones provocan errores intencionados.
--
-- Las pruebas deben ejecutarse individualmente y en orden.
--
-- No ejecutar el archivo completo sobre datos existentes.
--
-- Los identificadores utilizados corresponden a nuestra 
-- ejecución inicial y pueden variar en otras instalaciones.
--
-- Los PasswordHash utilizados son ficticios.
--
-- No representan contraseñas seguras.
--
-- =====================================================

USE TaskFlowDB;
GO


-- PRUEBA 1: Insertar un usuario válido

INSERT INTO Usuario(
    Nombre,
    Apellidos,
    Correo,
    PasswordHash,
    Rol
)
VALUES(
    'Carlos',
    'Garcia Lopez',
    'carlos@taskflow.test',
    'HASH_FICTICIO_NO_VALIDO',
    'ADMINISTRADOR'
);
GO


-- PRUEBA 2: Intentar insertar un correo duplicado
-- Resultado esperado: SQL Server debe rechazarlo.

INSERT INTO Usuario (
    Nombre,
    Apellidos,
    Correo,
    PasswordHash,
    Rol
)
VALUES (
    'Marta',
    'Fernandez Ruiz',
    'carlos@taskflow.test',
    'HASH_FICTICIO_NO_VALIDO',
    'EMPLEADO'
);
GO


-- PRUEBA 3: Intentar crear una tarea con un usuario inexistente
-- Resultado esperado: SQL Server debe rechazarla.

INSERT INTO Tarea (
    Titulo,
    Descripcion,
    IdCreador
)
VALUES (
    'Revisar ordenador',
    'Comprobar el funcionamiento del equipo',
    999
);
GO


-- PRUEBA 4: Insertar una tarea con un creador válido
-- Resultado esperado: la tarea debe crearse correctamente.

INSERT INTO Tarea (
    Titulo,
    Descripcion,
    IdCreador
)
VALUES (
    'Revisar ordenador',
    'Comprobar el funcionamiento del equipo',
    1
);
GO


-- PRUEBA 5: Insertar una incidencia válida relacionada con una tarea
-- Resultado esperado: la incidencia debe crearse correctamente.

INSERT INTO Incidencia (
    Titulo,
    Descripcion,
    IdCreador,
    IdTarea
)
VALUES (
    'El ordenador no arranca',
    'El equipo no responde al pulsar el botón de encendido',
    1,
    2
);
GO


-- PRUEBA 6: Resolver una incidencia sin descripción ni fecha
-- Resultado esperado: SQL Server debe rechazar el cambio.

UPDATE Incidencia
SET Estado = 'RESUELTA'
WHERE IdIncidencia = 1;
GO


-- PRUEBA 7: Resolver una incidencia correctamente
-- Resultado esperado: la actualización debe realizarse.

UPDATE Incidencia
SET
    Estado = 'RESUELTA',
    DescripcionResolucion = 'Se sustituyó la fuente de alimentación defectuosa',
    FechaResolucion = SYSDATETIME()
WHERE IdIncidencia = 1;
GO


-- PRUEBA 8: Intentar asignar una prioridad no permitida
-- Resultado esperado: SQL Server debe rechazar la actualización.

UPDATE Tarea
SET Prioridad = 'URGENTE'
WHERE IdTarea = 2;
GO
