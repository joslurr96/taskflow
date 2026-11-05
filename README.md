# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema de gestión orientado a empresas que permite organizar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

El proyecto se desarrolla como Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM).

El objetivo es desarrollar una solución compuesta por dos aplicaciones cliente, una API REST y una base de datos centralizada.

## Aplicaciopero ahoranes

El sistema estará compuesto por:

- **Aplicación de escritorio:** desarrollada en C# y Windows Forms, destinada a los administradores para gestionar usuarios, crear y asignar tareas y supervisar incidencias.
- **Aplicación Android:** desarrollada en Kotlin y Jetpack Compose, destinada a los empleados para consultar sus tareas, actualizar estados y registrar incidencias con fotografías.
- **API REST:** desarrollada con ASP.NET Core Web API, encargada de gestionar las peticiones, autenticar usuarios, aplicar permisos y centralizar el acceso a los datos.
- **Base de datos:** implementada en Microsoft SQL Server, almacena la información compartida del sistema.

Actualmente están implementadas la base de datos y las funcionalidades principales de la API REST, incluyendo autenticación JWT y autorización por roles. Las aplicaciones cliente se encuentran pendientes de desarrollo.

## Tecnologías

| Componente                   | Tecnología                              |
| ---------------------------- | --------------------------------------- |
| Aplicación de escritorio     | C# y Windows Forms                      |
| Aplicación Android           | Kotlin y Jetpack Compose                |
| API REST                     | ASP.NET Core Web API (.NET 10)          |
| Acceso a datos               | Entity Framework Core 10                |
| Base de datos                | Microsoft SQL Server Express            |
| Autenticación y autorización | JWT y roles                             |
| Persistencia local Android   | Room (previsto, pendiente de confirmar) |
| Entorno de desarrollo        | Visual Studio 2022 y Android Studio     |
| Control de versiones         | Git y GitHub                            |
| Diagramas                    | diagrams.net                            |

## Funcionalidades

El sistema contempla las siguientes funcionalidades:

- Autenticación mediante correo electrónico y contraseña.
- Gestión de usuarios con roles de administrador y empleado.
- Control de acceso a las operaciones según el rol y el usuario autenticado.
- Creación, asignación y seguimiento de tareas.
- Gestión de prioridades, estados y fechas.
- Consulta de tareas asignadas a cada empleado.
- Actualización del estado de las tareas propias.
- Registro, asignación y resolución de incidencias.
- Asociación opcional de incidencias a tareas.
- Incorporación de una fotografía opcional por incidencia.
- Consulta y actualización de información desde las aplicaciones Android y de escritorio.

Las funcionalidades principales de gestión, autenticación y autorización están implementadas en la API REST.

La integración de fotografías, las interfaces gráficas y la comunicación completa con las aplicaciones cliente siguen pendientes de desarrollo.

## Arquitectura general

TaskFlow utiliza una arquitectura cliente-servidor.

Las aplicaciones de escritorio y Android se comunicarán con una API REST desarrollada en ASP.NET Core, que utilizará Entity Framework Core para acceder a SQL Server.

```text
Aplicación Android ────┐
                       ├── API REST ── Entity Framework Core ── SQL Server
Aplicación Windows ────┘
```

La API está organizada en una solución .NET con los siguientes proyectos:

- **TaskFlow\.Api:** controladores HTTP, autenticación JWT, autorización por roles, configuración y contratos de entrada mediante DTOs.
- **TaskFlow\.Data:** acceso a la base de datos mediante Entity Framework Core y entidades generadas con Database-First.
- **TaskFlow\.Core:** proyecto reservado para la lógica de negocio y otros componentes compartidos.

## Base de datos

La base de datos `TaskFlowDB` está implementada en SQL Server y contiene tres entidades principales:

- **Usuario:** información de empleados y administradores, incluyendo sus roles, credenciales y estado de actividad.
- **Tarea:** tareas creadas por los usuarios, con información de asignación, prioridad, estado y fechas.
- **Incidencia:** incidencias registradas por los usuarios, con información de seguimiento, resolución y posible asociación a tareas.

Se han implementado relaciones mediante claves foráneas y restricciones de integridad, incluyendo claves primarias, valores predeterminados, restricciones `UNIQUE` y comprobaciones `CHECK`.

La base de datos ha sido sometida a pruebas de integridad referencial y validación de restricciones.

## API REST

La API está desarrollada con ASP.NET Core Web API sobre .NET 10.

El acceso a SQL Server se realiza mediante Entity Framework Core utilizando el enfoque **Database-First**, generando las entidades y el contexto a partir de la base de datos existente.

### Autenticación y autorización

Se ha implementado autenticación mediante JSON Web Tokens (JWT).

Los usuarios inician sesión utilizando su correo electrónico y contraseña. Tras validar las credenciales, la API genera un token JWT que permite identificar al usuario y su rol en las peticiones posteriores.

Se contemplan dos roles:

- **ADMINISTRADOR:** puede gestionar usuarios, tareas e incidencias.
- **EMPLEADO:** puede consultar sus tareas asignadas, actualizar su estado, registrar incidencias y resolver aquellas de las que sea responsable.

Las operaciones protegidas verifican la autenticación y los permisos correspondientes.

Durante el desarrollo, la clave de firma JWT se almacena mediante User Secrets, evitando incluirla directamente en el repositorio.

### Endpoints implementados

| Entidad       | Método | Endpoint                         | Funcionalidad                        |
| ------------- | ------ | -------------------------------- | ------------------------------------ |
| Autenticación | POST   | `/api/auth/login`                | Iniciar sesión y obtener JWT         |
| Usuarios      | GET    | `/api/usuarios`                  | Consultar usuarios                   |
| Usuarios      | GET    | `/api/usuarios/{id}`             | Consultar usuario por ID             |
| Usuarios      | POST   | `/api/usuarios`                  | Crear usuario                        |
| Usuarios      | PUT    | `/api/usuarios/{id}`             | Actualizar usuario                   |
| Usuarios      | DELETE | `/api/usuarios/{id}`             | Desactivar usuario                   |
| Tareas        | GET    | `/api/tareas`                    | Consultar tareas según permisos      |
| Tareas        | GET    | `/api/tareas/{id}`               | Consultar tarea por ID               |
| Tareas        | POST   | `/api/tareas`                    | Crear tarea                          |
| Tareas        | PUT    | `/api/tareas/{id}`               | Actualizar tarea                     |
| Tareas        | DELETE | `/api/tareas/{id}`               | Eliminar tarea                       |
| Tareas        | PATCH  | `/api/tareas/{id}/estado`        | Actualizar estado de tarea           |
| Incidencias   | GET    | `/api/incidencias`               | Consultar incidencias según permisos |
| Incidencias   | GET    | `/api/incidencias/{id}`          | Consultar incidencia por ID          |
| Incidencias   | POST   | `/api/incidencias`               | Crear incidencia                     |
| Incidencias   | PUT    | `/api/incidencias/{id}`          | Actualizar incidencia                |
| Incidencias   | DELETE | `/api/incidencias/{id}`          | Eliminar incidencia                  |
| Incidencias   | PATCH  | `/api/incidencias/{id}/resolver` | Resolver incidencia                  |

### Pruebas realizadas

Los endpoints se han probado mediante solicitudes HTTP desde Visual Studio, verificando distintos códigos de respuesta:

- `200 OK`: consulta o acción correcta.
- `201 Created`: creación correcta.
- `204 No Content`: actualización o eliminación correcta.
- `400 Bad Request`: petición inválida.
- `401 Unauthorized`: petición sin autenticación válida.
- `403 Forbidden`: usuario autenticado sin permisos suficientes.
- `404 Not Found`: recurso inexistente o no accesible según las restricciones implementadas.

También se han realizado pruebas de:

- Inicio de sesión y generación de tokens JWT.
- Acceso a operaciones según el rol del usuario.
- Restricción de consulta de tareas a los empleados asignados.
- Bloqueo de creación, modificación y eliminación de tareas por empleados.
- Actualización del estado de tareas propias.
- Registro de incidencias utilizando la identidad del usuario autenticado.
- Asignación de incidencias por administradores.
- Resolución de incidencias por sus responsables.
- Restricción del acceso a tareas e incidencias ajenas.

Estas pruebas corresponden a verificaciones funcionales manuales de la API. Las pruebas integrales del sistema se realizarán después de desarrollar las aplicaciones cliente.

## Estructura del repositorio

```text
TASKFLOW/
├── 01_Documentacion/
├── 02_BaseDatos/
├── 03_API/
│   └── TaskFlow/
│       ├── TaskFlow.Api/
│       ├── TaskFlow.Core/
│       └── TaskFlow.Data/
├── 04_Android/
├── 05_Desktop/
├── 06_Diagramas/
├── 07_Pruebas/
├── 08_Memoria_TFG/
├── README.md
└── .gitignore
```

## Estado del proyecto

**Fase actual: inicio del desarrollo de la aplicación de escritorio Windows Forms.**

### Fases completadas

- [x] Análisis funcional inicial y validación de la propuesta.
- [x] Creación y configuración del repositorio Git.
- [x] Diseño conceptual de las entidades Usuario, Tarea e Incidencia.
- [x] Elaboración del diagrama entidad-relación.
- [x] Diseño físico de la base de datos.
- [x] Implementación de la base de datos en SQL Server.
- [x] Pruebas de integridad de la base de datos.
- [x] Creación de la solución ASP.NET Core.
- [x] Configuración de Entity Framework Core mediante Database-First.
- [x] Implementación de los endpoints principales de usuarios, tareas e incidencias.
- [x] Implementación de autenticación mediante JWT.
- [x] Implementación de autorización por roles.
- [x] Restricciones de acceso a tareas e incidencias según el usuario autenticado.
- [x] Implementación de actualización de estados de tareas y resolución de incidencias.
- [x] Pruebas HTTP manuales de los endpoints y permisos principales.

### Fases pendientes

- [ ] Revisión final de validaciones, credenciales y seguridad de la API.
- [ ] Desarrollo de la aplicación de escritorio Windows Forms.
- [ ] Desarrollo de la aplicación Android.
- [ ] Integración completa entre aplicaciones y API.
- [ ] Pruebas integrales del sistema.
- [ ] Elaboración de la memoria y documentación final.

## Documentación

El repositorio incluye documentación del análisis funcional, el diseño de datos y los diagramas del sistema.

Entre los archivos iniciales se encuentran:

- `01_Documentacion/TaskFlow_Modelo_Datos_v0.1.md`: modelo conceptual inicial.
- `06_Diagramas/TaskFlow_Modelo_ER.drawio`: diagrama entidad-relación editable.

La documentación se ampliará durante el desarrollo del proyecto.

## Versionado

El proyecto utiliza Git y GitHub para el control de versiones y el seguimiento del desarrollo.

Los avances se registran mediante commits descriptivos asociados a las distintas fases del proyecto.

Cuando se alcance una primera versión completa y funcional del sistema, se definirá su versionado y se documentarán las novedades en un archivo `CHANGELOG.md`.
