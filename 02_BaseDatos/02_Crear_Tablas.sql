USE TaskFlowDB;
GO

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(150) NOT NULL,
    Correo NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    Departamento NVARCHAR(100) NULL,
    Puesto NVARCHAR(100) NULL,
    Rol NVARCHAR(20) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_Usuario_Rol
        CHECK (Rol IN ('ADMINISTRADOR', 'EMPLEADO'))
);
GO


CREATE TABLE Tarea (
    IdTarea INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(MAX) NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',
    Prioridad NVARCHAR(10) NOT NULL DEFAULT 'MEDIA',
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    IdCreador INT NOT NULL,
    IdAsignado INT NULL,
    Area NVARCHAR(100) NULL,
    FechaInicioPrevista DATE NULL,
    FechaLimite DATE NULL,
    FechaFinalizacion DATETIME2 NULL,

    CONSTRAINT FK_Tarea_Creador
        FOREIGN KEY (IdCreador)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT FK_Tarea_Asignado
        FOREIGN KEY (IdAsignado)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT CK_Tarea_Estado
        CHECK (Estado IN ('PENDIENTE', 'EN PROGRESO', 'COMPLETADA')),

    CONSTRAINT CK_Tarea_Prioridad
        CHECK (Prioridad IN ('BAJA', 'MEDIA', 'ALTA'))
);
GO


CREATE TABLE Incidencia (
    IdIncidencia INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(MAX) NULL,
    Prioridad NVARCHAR(10) NOT NULL DEFAULT 'MEDIA',
    Estado NVARCHAR(20) NOT NULL DEFAULT 'ABIERTA',
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    IdCreador INT NOT NULL,
    IdResponsable INT NULL,
    IdTarea INT NULL,
    FechaResolucion DATETIME2 NULL,
    DescripcionResolucion NVARCHAR(MAX) NULL,
    RutaFotografia NVARCHAR(500) NULL,

    CONSTRAINT FK_Incidencia_Creador
        FOREIGN KEY (IdCreador)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT FK_Incidencia_Responsable
        FOREIGN KEY (IdResponsable)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT FK_Incidencia_Tarea
        FOREIGN KEY (IdTarea)
        REFERENCES Tarea(IdTarea),

    CONSTRAINT CK_Incidencia_Prioridad
        CHECK (Prioridad IN ('BAJA', 'MEDIA', 'ALTA')),

    CONSTRAINT CK_Incidencia_Estado
        CHECK (Estado IN ('ABIERTA', 'EN PROCESO', 'RESUELTA')),

    CONSTRAINT CK_Incidencia_Resolucion
        CHECK (
            Estado <> 'RESUELTA'
            OR (
                DescripcionResolucion IS NOT NULL
                AND LEN(TRIM(DescripcionResolucion)) > 0
                AND FechaResolucion IS NOT NULL
            )
        )
);
GO

