# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema orientado a empresas que permite gestionar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

El proyecto se desarrolla como Trabajo de Fin de Ciclo del Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM).

## Aplicaciones

El sistema estará compuesto por:

- **Aplicación de escritorio:** destinada a los administradores para gestionar empleados, crear y asignar tareas y supervisar incidencias.
- **Aplicación Android:** destinada a los empleados para consultar sus tareas, actualizar estados y registrar incidencias con fotografías.
- **API REST:** permitirá la comunicación entre las aplicaciones y centralizará las reglas de negocio.
- **Base de datos:** almacenará la información compartida del sistema.

## Tecnologías previstas

| Componente | Tecnología |
|---|---|
| Aplicación de escritorio | C# y Windows Forms |
| Aplicación Android | Kotlin y Jetpack Compose |
| API REST | ASP.NET Core Web API (propuesta) |
| Base de datos | Microsoft SQL Server |
| Persistencia local Android | Room |
| Control de versiones | Git y GitHub |
| Diagramas | diagrams.net |

Las tecnologías podrán ajustarse durante el desarrollo según las necesidades del proyecto.

## Funcionalidades previstas

- Autenticación y gestión de usuarios con roles de administrador y empleado.
- Creación, asignación y seguimiento de tareas.
- Gestión de prioridades, estados y fechas.
- Registro y resolución de incidencias.
- Asociación opcional de incidencias a tareas.
- Incorporación de una fotografía opcional por incidencia.
- Consulta de información desde las aplicaciones Android y de escritorio.

## Arquitectura general

Las aplicaciones se comunicarán con una API REST, que centralizará el acceso a la base de datos.

```text
Aplicación Android ──┐
                     ├── API REST ── SQL Server
Aplicación Desktop ──┘
```

## Estructura del repositorio

```text
TASKFLOW/
├── 01_Documentacion/
├── 02_BaseDatos/
├── 03_API/
├── 04_Android/
├── 05_Desktop/
├── 06_Diagramas/
├── 07_Pruebas/
├── 08_Memoria_TFG/
├── README.md
└── .gitignore
```

## Estado del proyecto

**Fase actual: diseño físico y preparación de la base de datos.**

- [x] Análisis funcional inicial.
- [x] Creación y configuración del repositorio Git.
- [x] Diseño conceptual de las entidades USUARIO, TAREA e INCIDENCIA.
- [x] Elaboración del diagrama entidad-relación.
- [ ] Diseño físico de la base de datos.
- [ ] Implementación de la base de datos en SQL Server.
- [ ] Desarrollo de la API REST.
- [ ] Desarrollo de la aplicación de escritorio.
- [ ] Desarrollo de la aplicación Android.
- [ ] Integración y pruebas del sistema.

## Documentación

- `01_Documentacion/TaskFlow_Modelo_Datos_v0.1.md`: modelo conceptual inicial de datos.
- `06_Diagramas/TaskFlow_Modelo_ER.drawio`: diagrama entidad-relación editable.

## Versionado

El proyecto utiliza Git y GitHub para el control de versiones y el seguimiento del desarrollo.

Los cambios se registran mediante commits descriptivos. Cuando exista una primera implementación funcional, se definirán versiones del software y se documentarán sus novedades en un archivo `CHANGELOG.md`.
