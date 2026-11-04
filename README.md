# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema de gestión orientado a empresas que permite organizar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

El proyecto se desarrolla como Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM).

El objetivo es desarrollar una solución compuesta por dos aplicaciones cliente, una API REST y una base de datos centralizada.

## Aplicaciones

El sistema estará compuesto por:

- **Aplicación de escritorio:** desarrollada en C# y Windows Forms, destinada a los administradores para gestionar empleados, crear y asignar tareas y supervisar incidencias.
- **Aplicación Android:** desarrollada en Kotlin y Jetpack Compose, destinada a los empleados para consultar tareas, actualizar estados y registrar incidencias con fotografías.
- **API REST:** desarrollada con ASP.NET Core Web API, encargada de gestionar las peticiones de las aplicaciones y centralizar el acceso a los datos.
- **Base de datos:** implementada en Microsoft SQL Server, almacena la información compartida del sistema.

Actualmente están implementadas la base de datos y las operaciones principales de la API REST. Las aplicaciones cliente se encuentran pendientes de desarrollo.

## Tecnologías

| Componente | Tecnología |
|---|---|
| Aplicación de escritorio | C# y Windows Forms |
| Aplicación Android | Kotlin y Jetpack Compose |
| API REST | ASP.NET Core Web API (.NET 10) |
| Acceso a datos | Entity Framework Core 10 |
| Base de datos | Microsoft SQL Server Express |
| Persistencia local Android | Room (previsto, pendiente de confirmar) |
| Entorno de desarrollo | Visual Studio 2022 y Android Studio |
| Control de versiones | Git y GitHub |
| Diagramas | diagrams.net |

## Funcionalidades

El sistema contempla las siguientes funcionalidades:

- Autenticación y gestión de usuarios con roles de administrador y empleado.
- Creación, asignación y seguimiento de tareas.
- Gestión de prioridades, estados y fechas.
- Registro y resolución de incidencias.
- Asociación opcional de incidencias a tareas.
- Incorporación de una fotografía opcional por incidencia.
- Consulta y actualización de información desde las aplicaciones Android y de escritorio.

Las operaciones básicas de gestión de datos ya están implementadas en la API REST. La autenticación, la autorización y las interfaces de usuario están pendientes de desarrollo.

## Arquitectura general

TaskFlow utiliza una arquitectura cliente-servidor.

Las aplicaciones de escritorio y Android se comunicarán con una API REST desarrollada en ASP.NET Core, que utilizará Entity Framework Core para acceder a SQL Server.

```text
Aplicación Android ────┐
                       ├── API REST ── Entity Framework Core ── SQL Server
Aplicación Windows ────┘
```

La API está organizada en una solución .NET con los siguientes proyectos:

- **TaskFlow.Api:** controladores HTTP, configuración y contratos de entrada mediante DTOs.
- **TaskFlow.Data:** acceso a la base de datos mediante Entity Framework Core y entidades generadas con Database-First.
- **TaskFlow.Core:** proyecto reservado para la lógica de negocio y otros componentes compartidos.

## Base de datos

La base de datos `TaskFlowDB` está implementada en SQL Server y contiene tres entidades principales:

- **Usuario:** información de los empleados y administradores, incluyendo sus roles y estado de actividad.
- **Tarea:** tareas creadas por los usuarios, con información de asignación, prioridad, estado y fechas.
- **Incidencia:** incidencias registradas por los usuarios, con información de seguimiento, resolución y posible asociación a tareas.

Se han implementado relaciones mediante claves foráneas y restricciones de integridad, incluyendo claves primarias, valores predeterminados, restricciones `UNIQUE` y comprobaciones `CHECK`.

La base de datos ha sido sometida a pruebas de integridad referencial y validación de restricciones.

## API REST

La API está desarrollada con ASP.NET Core Web API sobre .NET 10.

El acceso a SQL Server se realiza mediante Entity Framework Core utilizando el enfoque **Database-First**, generando las entidades y el contexto a partir de la base de datos existente.

### Endpoints implementados

| Entidad | Método | Endpoint | Funcionalidad |
|---|---|---|---|
| Usuarios | GET | `/api/usuarios` | Consultar usuarios |
| Usuarios | GET | `/api/usuarios/{id}` | Consultar usuario por ID |
| Usuarios | POST | `/api/usuarios` | Crear usuario |
| Usuarios | PUT | `/api/usuarios/{id}` | Actualizar usuario |
| Tareas | GET | `/api/tareas` | Consultar tareas |
| Tareas | GET | `/api/tareas/{id}` | Consultar tarea por ID |
| Tareas | POST | `/api/tareas` | Crear tarea |
| Tareas | PUT | `/api/tareas/{id}` | Actualizar tarea |
| Tareas | DELETE | `/api/tareas/{id}` | Eliminar tarea |
| Incidencias | GET | `/api/incidencias` | Consultar incidencias |
| Incidencias | GET | `/api/incidencias/{id}` | Consultar incidencia por ID |
| Incidencias | POST | `/api/incidencias` | Crear incidencia |
| Incidencias | PUT | `/api/incidencias/{id}` | Actualizar incidencia |
| Incidencias | DELETE | `/api/incidencias/{id}` | Eliminar incidencia |

### Pruebas realizadas

Los endpoints se han probado mediante solicitudes HTTP desde Visual Studio, verificando distintos códigos de respuesta:

- `200 OK`: consulta correcta.
- `201 Created`: creación correcta.
- `204 No Content`: actualización o eliminación correcta.
- `400 Bad Request`: petición inválida.
- `404 Not Found`: recurso inexistente.

También se ha comprobado la actualización de estados de tareas e incidencias, incluyendo la resolución de incidencias con su correspondiente información de resolución.

Estas pruebas corresponden a verificaciones funcionales manuales de la API.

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

**Fase actual: API REST funcional a nivel de operaciones básicas y preparación de las aplicaciones cliente.**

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
- [x] Pruebas HTTP manuales de los endpoints implementados.
- [ ] Revisión final de validaciones, seguridad y autorización de la API.
- [ ] Desarrollo de la aplicación de escritorio.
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