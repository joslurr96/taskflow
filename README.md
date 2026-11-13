
# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema de gestión orientado a empresas que permite organizar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

El proyecto se desarrolla como Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM).

El objetivo es desarrollar una solución multiplataforma compuesta por dos aplicaciones cliente, una API REST y una base de datos centralizada.

La solución sigue una arquitectura cliente-servidor que permite compartir la información entre las aplicaciones y mantener centralizadas las operaciones de acceso a datos, autenticación y autorización.

Actualmente están implementadas la base de datos, la API REST y las principales funcionalidades de la aplicación de escritorio Windows Forms.

La aplicación Android constituye la siguiente fase de desarrollo.

## Objetivos del proyecto

Los objetivos principales de TaskFlow son:

- Centralizar la gestión de tareas e incidencias de una empresa.
- Facilitar la asignación y seguimiento del trabajo.
- Permitir diferentes operaciones según el rol del usuario.
- Proporcionar una aplicación de escritorio para administradores.
- Proporcionar una aplicación Android para empleados.
- Mantener la información sincronizada mediante una API REST.
- Garantizar la integridad de los datos mediante SQL Server.
- Implementar autenticación y autorización mediante JWT.
- Aplicar una arquitectura modular que facilite el mantenimiento.
- Integrar los conocimientos adquiridos durante el ciclo DAM.

## Aplicaciones

El sistema está compuesto por los siguientes componentes.

### Aplicación de escritorio

Desarrollada en **C# y Windows Forms**, está destinada a los administradores.

Permite realizar operaciones de gestión y supervisión mediante una interfaz gráfica conectada con la API REST.

Funcionalidades implementadas:

- Inicio de sesión mediante correo electrónico y contraseña.
- Autenticación de las peticiones mediante JWT.
- Consulta y gestión de usuarios.
- Creación y modificación de usuarios.
- Desactivación de usuarios.
- Consulta y gestión de tareas.
- Creación, edición y eliminación de tareas.
- Asignación de tareas a empleados.
- Gestión de prioridades, estados y fechas.
- Consulta y gestión de incidencias.
- Creación, edición y eliminación de incidencias.
- Asignación de responsables a incidencias.
- Asociación opcional de incidencias a tareas.
- Registro de la resolución de incidencias.
- Búsqueda y filtrado de información.
- Visualización de listados y estadísticas básicas.

La aplicación utiliza formularios Windows Forms, controles de usuario, tablas `DataGridView` y peticiones HTTP para comunicarse con la API.

Las operaciones principales de usuarios, tareas e incidencias han sido implementadas y probadas manualmente.

### Aplicación Android

Desarrollada en **Kotlin y Jetpack Compose**, estará destinada a los empleados.

Funcionalidades previstas:

- Inicio de sesión mediante credenciales.
- Autenticación mediante JWT.
- Consulta de tareas asignadas.
- Visualización de los detalles de cada tarea.
- Actualización del estado de las tareas propias.
- Consulta de incidencias accesibles al empleado.
- Registro de nuevas incidencias.
- Asociación de incidencias a tareas.
- Incorporación opcional de fotografías.
- Resolución de incidencias asignadas.
- Comunicación con la API REST.

Esta aplicación se encuentra pendiente de desarrollo.

### API REST

Desarrollada con **ASP.NET Core Web API sobre .NET 10**.

Actúa como intermediaria entre las aplicaciones cliente y la base de datos.

Sus responsabilidades principales son:

- Recibir y procesar peticiones HTTP.
- Validar los datos recibidos.
- Autenticar usuarios.
- Generar y validar tokens JWT.
- Aplicar autorización basada en roles.
- Restringir operaciones según el usuario autenticado.
- Gestionar usuarios, tareas e incidencias.
- Acceder a SQL Server mediante Entity Framework Core.
- Devolver respuestas HTTP y datos en formato JSON.

Los endpoints principales están implementados y han sido sometidos a pruebas funcionales manuales.

### Base de datos

Implementada en **Microsoft SQL Server Express**.

Almacena la información centralizada del sistema:

- Usuarios.
- Tareas.
- Incidencias.
- Relaciones entre entidades.
- Estados, prioridades y fechas.
- Información de asignación y resolución.

La estructura incorpora claves primarias, claves foráneas y restricciones de integridad.

## Tecnologías

| Componente | Tecnología |
|---|---|
| Aplicación de escritorio | C# y Windows Forms |
| Aplicación Android | Kotlin y Jetpack Compose |
| API REST | ASP.NET Core Web API (.NET 10) |
| Acceso a datos | Entity Framework Core 10 |
| Enfoque de persistencia | Database-First |
| Base de datos | Microsoft SQL Server Express |
| Autenticación | JSON Web Tokens (JWT) |
| Autorización | Roles y restricciones por usuario |
| Comunicación | HTTP/HTTPS y JSON |
| Persistencia local Android | Room (opcional, pendiente de confirmar) |
| Entorno .NET | Visual Studio 2022 |
| Entorno Android | Android Studio |
| Edición y documentación | Visual Studio Code |
| Control de versiones | Git y GitHub |
| Diagramas | diagrams.net |
| Lenguaje de consultas | SQL / T-SQL |

## Funcionalidades

### Autenticación y autorización

- Inicio de sesión mediante correo electrónico y contraseña.
- Validación de credenciales desde la API.
- Generación de tokens JWT.
- Identificación del usuario autenticado.
- Identificación del rol del usuario.
- Protección de endpoints mediante autorización.
- Restricción de operaciones según el rol.
- Restricción de acceso a determinados recursos según el usuario.

### Gestión de usuarios

- Consultar usuarios registrados.
- Consultar un usuario por su identificador.
- Crear nuevos usuarios.
- Modificar información de usuarios existentes.
- Asignar roles de administrador o empleado.
- Gestionar el estado activo de los usuarios.
- Desactivar usuarios.
- Evitar correos electrónicos duplicados.

### Gestión de tareas

- Consultar tareas.
- Consultar los detalles de una tarea.
- Crear nuevas tareas.
- Modificar tareas existentes.
- Eliminar tareas.
- Asignar tareas a empleados.
- Establecer prioridades.
- Gestionar estados.
- Registrar fechas de creación y vencimiento.
- Asociar tareas a un área de trabajo.
- Permitir que los empleados consulten sus tareas asignadas.
- Permitir la actualización del estado de tareas propias.

### Gestión de incidencias

- Consultar incidencias.
- Consultar los detalles de una incidencia.
- Crear nuevas incidencias.
- Modificar incidencias existentes.
- Eliminar incidencias.
- Asignar responsables.
- Establecer prioridades.
- Gestionar estados.
- Asociar opcionalmente una incidencia a una tarea.
- Registrar la descripción de resolución.
- Registrar la fecha de resolución.
- Permitir la resolución por parte del responsable autorizado.

La incorporación y almacenamiento de fotografías se encuentra pendiente de implementación.

### Búsqueda y filtrado

La aplicación de escritorio incorpora mecanismos para facilitar la consulta de información.

Entre ellos:

- Búsqueda de registros.
- Filtrado por estados.
- Filtrado por prioridades.
- Filtrado por responsables.
- Visualización de resultados en tablas.
- Actualización de listados tras realizar operaciones.
- Contadores y estadísticas básicas.

## Arquitectura general

TaskFlow utiliza una arquitectura **cliente-servidor**.

Las aplicaciones cliente no acceden directamente a SQL Server.

Toda la comunicación con la base de datos se realiza a través de la API REST.

```text
┌────────────────────────────┐
│ Aplicación Windows Forms   │
│ C# - Administradores       │
└─────────────┬──────────────┘
              │
              │ HTTP/HTTPS + JSON
              │
              ▼
┌────────────────────────────┐
│                            │
│        API REST            │
│    ASP.NET Core .NET 10    │
│                            │
│ - Autenticación JWT        │
│ - Autorización por roles   │
│ - Validación de datos      │
│ - Lógica de operaciones    │
│                            │
└─────────────┬──────────────┘
              ▲
              │ HTTP/HTTPS + JSON
              │
┌─────────────┴──────────────┐
│ Aplicación Android         │
│ Kotlin - Empleados         │
└────────────────────────────┘

              API REST
                 │
                 ▼
       Entity Framework Core
                 │
                 ▼
       Microsoft SQL Server
                 │
                 ▼
             TaskFlowDB
```

### Organización de la solución .NET

La solución está organizada en varios proyectos.

**TaskFlow.Api**

Contiene:

- Controladores HTTP.
- Endpoints REST.
- Autenticación JWT.
- Autorización.
- Configuración de servicios.
- DTOs de entrada.
- Acceso a la capa de datos.

**TaskFlow.Data**

Contiene:

- Entidades generadas desde SQL Server.
- Contexto de Entity Framework Core.
- Configuración de acceso a datos.
- Componentes relacionados con la persistencia.

Se utiliza el enfoque Database-First.

**TaskFlow.Core**

Proyecto reservado para lógica de negocio y componentes compartidos que puedan necesitarse durante la evolución del sistema.

**TaskFlow.Desktop**

Contiene la aplicación Windows Forms destinada a administradores.

Incluye:

- Formularios de inicio de sesión y gestión.
- Controles de usuario.
- Formularios de creación y edición.
- DTOs para intercambiar datos con la API.
- Comunicación HTTP mediante `HttpClient`.
- Gestión de la sesión autenticada.
- Tablas, filtros y controles de interfaz.

## Base de datos

La base de datos principal se denomina:

`TaskFlowDB`

Está implementada en Microsoft SQL Server.

### Entidad Usuario

Almacena los datos de administradores y empleados.

Campos principales:

| Campo | Descripción |
|---|---|
| IdUsuario | Identificador único |
| Nombre | Nombre del usuario |
| Apellidos | Apellidos |
| Correo | Correo electrónico único |
| PasswordHash | Contraseña almacenada mediante hash |
| Telefono | Teléfono opcional |
| Departamento | Departamento |
| Puesto | Puesto de trabajo |
| Rol | ADMINISTRADOR o EMPLEADO |
| Activo | Estado de actividad |

### Entidad Tarea

Almacena las tareas gestionadas en el sistema.

| Campo | Descripción |
|---|---|
| IdTarea | Identificador único |
| Titulo | Título de la tarea |
| Descripcion | Descripción |
| Estado | Estado actual |
| Prioridad | Prioridad |
| FechaCreacion | Fecha de creación |
| IdCreador | Usuario creador |
| IdAsignado | Empleado asignado |
| Area | Área de trabajo |
| FechaVencimiento | Fecha límite opcional |

Estados permitidos:

- `PENDIENTE`
- `EN PROCESO`
- `COMPLETADA`

Prioridades permitidas:

- `BAJA`
- `MEDIA`
- `ALTA`

### Entidad Incidencia

Almacena las incidencias registradas en el sistema.

| Campo | Descripción |
|---|---|
| IdIncidencia | Identificador único |
| Titulo | Título de la incidencia |
| Descripcion | Descripción |
| Prioridad | Prioridad |
| Estado | Estado actual |
| FechaCreacion | Fecha de creación |
| IdCreador | Usuario creador |
| IdResponsable | Responsable asignado |
| IdTarea | Tarea relacionada opcional |
| DescripcionResolucion | Descripción de la solución |
| FechaResolucion | Fecha de resolución |
| RutaFotografia | Referencia opcional a fotografía |

Estados permitidos:

- `ABIERTA`
- `EN PROCESO`
- `RESUELTA`

Prioridades permitidas:

- `BAJA`
- `MEDIA`
- `ALTA`

Una incidencia marcada como `RESUELTA` debe disponer de una descripción y una fecha de resolución.

### Integridad de datos

Se han implementado:

- Claves primarias `PRIMARY KEY`.
- Identificadores autoincrementales `IDENTITY`.
- Relaciones mediante claves foráneas `FOREIGN KEY`.
- Restricciones `NOT NULL`.
- Restricciones `UNIQUE`.
- Valores predeterminados `DEFAULT`.
- Validaciones mediante `CHECK`.

Se han realizado pruebas para verificar:

- Inserción de registros válidos.
- Rechazo de correos duplicados.
- Rechazo de referencias inexistentes.
- Validación de estados y prioridades.
- Restricciones de resolución de incidencias.

## API REST

La API utiliza ASP.NET Core Web API y Entity Framework Core 10.

El acceso a SQL Server se realiza mediante **Database-First**, generando las entidades y el contexto a partir de la base de datos existente.

### Autenticación

Los usuarios inician sesión utilizando su correo electrónico y contraseña.

Cuando las credenciales son correctas, la API genera un token JWT.

El cliente utiliza este token en las peticiones posteriores mediante la cabecera:

```http
Authorization: Bearer <token>
```

La clave de firma JWT se configura mediante User Secrets durante el desarrollo para evitar incluirla directamente en el repositorio.

### Roles y permisos

El sistema contempla dos roles.

**ADMINISTRADOR**

Puede gestionar usuarios, tareas e incidencias mediante los endpoints autorizados.

**EMPLEADO**

Puede consultar las tareas asignadas, actualizar sus estados, registrar incidencias y resolver aquellas de las que sea responsable, según las restricciones implementadas.

La API comprueba los permisos correspondientes antes de ejecutar las operaciones protegidas.

### Endpoints implementados

#### Autenticación

| Método | Endpoint | Funcionalidad |
|---|---|---|
| POST | `/api/auth/login` | Iniciar sesión y obtener JWT |

#### Usuarios

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | `/api/usuarios` | Consultar usuarios |
| GET | `/api/usuarios/{id}` | Consultar usuario por ID |
| POST | `/api/usuarios` | Crear usuario |
| PUT | `/api/usuarios/{id}` | Actualizar usuario |
| DELETE | `/api/usuarios/{id}` | Desactivar usuario |

#### Tareas

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | `/api/tareas` | Consultar tareas según permisos |
| GET | `/api/tareas/{id}` | Consultar tarea por ID |
| POST | `/api/tareas` | Crear tarea |
| PUT | `/api/tareas/{id}` | Actualizar tarea |
| DELETE | `/api/tareas/{id}` | Eliminar tarea |
| PATCH | `/api/tareas/{id}/estado` | Actualizar estado de tarea |

#### Incidencias

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | `/api/incidencias` | Consultar incidencias según permisos |
| GET | `/api/incidencias/{id}` | Consultar incidencia por ID |
| POST | `/api/incidencias` | Crear incidencia |
| PUT | `/api/incidencias/{id}` | Actualizar incidencia |
| DELETE | `/api/incidencias/{id}` | Eliminar incidencia |
| PATCH | `/api/incidencias/{id}/resolver` | Resolver incidencia |

### Códigos de respuesta HTTP

Durante las pruebas se han verificado diferentes respuestas:

| Código | Significado |
|---|---|
| 200 OK | Consulta o acción correcta |
| 201 Created | Recurso creado correctamente |
| 204 No Content | Operación correcta sin contenido |
| 400 Bad Request | Petición inválida |
| 401 Unauthorized | Autenticación ausente o inválida |
| 403 Forbidden | Permisos insuficientes |
| 404 Not Found | Recurso inexistente o no accesible |

### Pruebas realizadas

Se han realizado pruebas funcionales manuales de:

- Inicio de sesión.
- Generación de tokens JWT.
- Acceso a endpoints protegidos.
- Restricciones según roles.
- Consulta de tareas asignadas.
- Bloqueo de operaciones no autorizadas.
- Actualización de estados de tareas.
- Registro de incidencias.
- Asignación de responsables.
- Resolución de incidencias.
- Restricción de acceso a recursos ajenos.

Las pruebas integrales del sistema completo siguen pendientes.

## Aplicación de escritorio Windows Forms

La aplicación de escritorio constituye el cliente de administración de TaskFlow.

Está desarrollada en C# y se comunica con la API REST mediante peticiones HTTP.

### Inicio de sesión

El administrador introduce sus credenciales.

La aplicación envía la solicitud de autenticación a la API y utiliza el token JWT recibido para realizar operaciones protegidas.

### Gestión de usuarios

Se ha implementado una interfaz para consultar y administrar usuarios.

Permite:

- Visualizar usuarios.
- Crear usuarios.
- Editar sus datos.
- Gestionar roles.
- Desactivar usuarios.
- Actualizar el listado después de las operaciones.

### Gestión de tareas

Se ha implementado una pantalla de administración de tareas.

Permite:

- Visualizar tareas registradas.
- Crear tareas.
- Modificar tareas existentes.
- Eliminar tareas.
- Seleccionar empleados asignados.
- Configurar prioridades y estados.
- Gestionar información y fechas de las tareas.
- Consultar la información mediante la interfaz gráfica.

### Gestión de incidencias

Se ha implementado una pantalla de administración de incidencias.

Permite:

- Visualizar las incidencias registradas.
- Buscar incidencias.
- Filtrar por estado.
- Filtrar por prioridad.
- Filtrar por responsable.
- Consultar estadísticas básicas.
- Crear incidencias.
- Editar incidencias.
- Eliminar incidencias con confirmación.
- Asignar responsables.
- Relacionar incidencias con tareas.
- Modificar el estado.
- Registrar una descripción de resolución.

Se ha comprobado el funcionamiento de la creación, edición, resolución y eliminación de incidencias mediante la interfaz gráfica.

### Comunicación con la API

La aplicación utiliza `HttpClient` para comunicarse con los endpoints REST.

Los datos se intercambian en formato JSON mediante objetos DTO.

Las operaciones de consulta, creación, modificación y eliminación se realizan de forma asíncrona.

Después de guardar o eliminar registros, se actualizan los listados correspondientes.

## Aplicación Android

La aplicación Android será desarrollada en Kotlin utilizando Jetpack Compose.

Su objetivo es proporcionar a los empleados acceso a sus tareas e incidencias desde dispositivos móviles.

### Funcionalidades previstas

**Autenticación**

- Pantalla de inicio de sesión.
- Envío de credenciales a la API.
- Recepción y utilización del token JWT.
- Control de acceso a las pantallas protegidas.

**Tareas**

- Consulta de tareas asignadas.
- Visualización de información detallada.
- Actualización de estados.
- Comunicación con la API.

**Incidencias**

- Consulta de incidencias accesibles.
- Registro de nuevas incidencias.
- Selección de prioridad.
- Asociación opcional a tareas.
- Incorporación opcional de fotografías.
- Resolución de incidencias autorizadas.

### Tecnologías previstas

- Kotlin.
- Jetpack Compose.
- Android Studio.
- API REST.
- JSON.
- Autenticación JWT.

Se valorará la utilización de Room para persistencia local si el alcance y el tiempo disponible lo permiten.

## Estructura del repositorio

```text
TASKFLOW/
│
├── 01_Documentacion/
│
├── 02_BaseDatos/
│   ├── 01_Crear_BaseDatos.sql
│   ├── 02_Crear_Tablas.sql
│   └── 03_Pruebas_BaseDatos.sql
│
├── 03_API/
│   └── TaskFlow/
│       ├── TaskFlow.Api/
│       ├── TaskFlow.Core/
│       ├── TaskFlow.Data/
│       └── TaskFlow.Desktop/
│           ├── DTOs/
│           ├── Forms/
│           └── UserControls/
│
├── 04_Android/
│
├── 05_Desktop/
│
├── 06_Diagramas/
│
├── 07_Pruebas/
│
├── 08_Memoria_TFG/
│
├── README.md
└── .gitignore
```

La aplicación Windows Forms se encuentra integrada en la solución .NET situada en `03_API/TaskFlow/`.

Las carpetas reservadas para fases posteriores se utilizarán según las necesidades del desarrollo.

## Estado del proyecto

**Fecha de actualización: 13 de noviembre de 2026.**

**Fase actual: preparación del desarrollo de la aplicación Android.**

### Fases completadas

#### Análisis y diseño

- [x] Análisis funcional inicial.
- [x] Validación de la propuesta por el profesorado.
- [x] Definición de objetivos y alcance.
- [x] Identificación de usuarios y roles.
- [x] Diseño conceptual de las entidades.
- [x] Elaboración del diagrama entidad-relación.
- [x] Definición de la arquitectura general.

#### Base de datos

- [x] Creación de TaskFlowDB.
- [x] Creación de las tablas Usuario, Tarea e Incidencia.
- [x] Configuración de claves primarias.
- [x] Configuración de claves foráneas.
- [x] Implementación de restricciones de integridad.
- [x] Pruebas de inserción y validación.
- [x] Versionado de los scripts SQL.

#### API REST

- [x] Creación de la solución ASP.NET Core.
- [x] Configuración de Entity Framework Core.
- [x] Implementación de Database-First.
- [x] Implementación de endpoints de usuarios.
- [x] Implementación de endpoints de tareas.
- [x] Implementación de endpoints de incidencias.
- [x] Implementación de autenticación JWT.
- [x] Implementación de autorización por roles.
- [x] Restricciones según usuario autenticado.
- [x] Actualización de estados de tareas.
- [x] Resolución de incidencias.
- [x] Pruebas HTTP manuales de los endpoints.

#### Aplicación de escritorio

- [x] Creación del proyecto Windows Forms.
- [x] Implementación del inicio de sesión.
- [x] Integración con la API REST.
- [x] Gestión de sesión y token JWT.
- [x] Desarrollo de la pantalla de usuarios.
- [x] Consulta y gestión de usuarios.
- [x] Desarrollo de la pantalla de tareas.
- [x] Creación de tareas.
- [x] Edición de tareas.
- [x] Eliminación de tareas.
- [x] Desarrollo de la pantalla de incidencias.
- [x] Consulta de incidencias.
- [x] Búsqueda y filtrado de incidencias.
- [x] Creación de incidencias.
- [x] Edición de incidencias.
- [x] Resolución de incidencias.
- [x] Eliminación de incidencias.
- [x] Actualización de listados y estadísticas.
- [x] Pruebas funcionales manuales de las operaciones principales.

### Fases pendientes

#### Aplicación Android

- [ ] Crear y configurar el proyecto Android.
- [ ] Definir la estructura inicial de la aplicación.
- [ ] Implementar la navegación entre pantallas.
- [ ] Diseñar la pantalla de inicio de sesión.
- [ ] Conectar Android con la API REST.
- [ ] Implementar autenticación JWT.
- [ ] Gestionar la sesión del empleado.
- [ ] Mostrar tareas asignadas.
- [ ] Mostrar detalles de las tareas.
- [ ] Permitir actualizar estados de tareas.
- [ ] Mostrar incidencias accesibles.
- [ ] Implementar registro de incidencias.
- [ ] Implementar resolución de incidencias.
- [ ] Integrar fotografías si el tiempo disponible lo permite.

#### Integración y pruebas

- [ ] Revisar validaciones y seguridad de la API.
- [ ] Revisar la gestión de errores de las aplicaciones.
- [ ] Probar los flujos completos entre clientes y API.
- [ ] Verificar restricciones según roles.
- [ ] Verificar integridad de los datos.
- [ ] Realizar pruebas integrales del sistema.
- [ ] Corregir errores detectados.
- [ ] Revisar la presentación final de las interfaces.

#### Documentación y entrega

- [ ] Actualizar la documentación técnica.
- [ ] Documentar las pruebas realizadas.
- [ ] Incorporar capturas de las aplicaciones.
- [ ] Elaborar la memoria final del TFG.
- [ ] Preparar la demostración del sistema.
- [ ] Revisar el repositorio.
- [ ] Preparar la entrega final.

## Pruebas y validación

Durante el desarrollo se realizan pruebas manuales de los distintos componentes.

### Base de datos

Se comprueba:

- Integridad referencial.
- Restricciones de campos obligatorios.
- Unicidad de correos electrónicos.
- Validez de estados y prioridades.
- Reglas de resolución de incidencias.

### API REST

Se comprueba:

- Funcionamiento de endpoints.
- Autenticación.
- Autorización.
- Respuestas HTTP.
- Validación de datos.
- Restricciones de acceso.

### Aplicación de escritorio

Se comprueba:

- Inicio de sesión.
- Consulta de información.
- Creación de registros.
- Modificación de registros.
- Eliminación de registros.
- Actualización de tablas.
- Funcionamiento de filtros.
- Resolución de incidencias.

### Pruebas pendientes

Quedan pendientes las pruebas integrales con la aplicación Android y la validación final del sistema completo.

## Seguridad

TaskFlow incorpora diferentes medidas de seguridad.

### Medidas implementadas

- Almacenamiento de contraseñas mediante hash.
- Autenticación basada en JWT.
- Autorización mediante roles.
- Restricciones de acceso según usuario autenticado.
- Validación de datos desde la API.
- Restricciones de integridad en SQL Server.
- Almacenamiento de la clave JWT mediante User Secrets durante el desarrollo.

### Revisiones pendientes

- Revisión final de configuración y credenciales.
- Comprobación de que no se publican secretos.
- Revisión de mensajes de error.
- Verificación de permisos en los flujos completos.
- Pruebas finales de autenticación y autorización.

## Documentación

El repositorio incluye documentación del análisis funcional, el modelo de datos y los diagramas del sistema.

Entre los archivos del proyecto se encuentran:

- `01_Documentacion/TaskFlow_Modelo_Datos_v0.1.md`: modelo conceptual inicial.
- `06_Diagramas/TaskFlow_Modelo_ER.drawio`: diagrama entidad-relación editable.
- `02_BaseDatos/01_Crear_BaseDatos.sql`: creación de la base de datos.
- `02_BaseDatos/02_Crear_Tablas.sql`: definición de tablas y restricciones.
- `02_BaseDatos/03_Pruebas_BaseDatos.sql`: pruebas de integridad.

La documentación se ampliará con las decisiones técnicas, pruebas, capturas de pantalla y resultados finales.

## Versionado

El proyecto utiliza Git y GitHub para el control de versiones.

El desarrollo se realiza de forma incremental, registrando los avances mediante commits descriptivos.

Se mantiene un repositorio privado durante el desarrollo del TFG.

Cuando se alcance una primera versión completa y funcional del sistema, se podrá establecer un versionado formal y documentar las novedades en un archivo `CHANGELOG.md`.

## Próximos pasos

La siguiente fase consiste en comenzar el desarrollo de la aplicación Android.

El primer objetivo será conseguir un flujo funcional que permita:

1. Iniciar sesión desde Android.
2. Obtener el token JWT desde la API.
3. Consultar las tareas asignadas al empleado.
4. Mostrar sus detalles.
5. Actualizar el estado de una tarea.

Posteriormente se incorporará la gestión de incidencias y se realizarán las pruebas integrales del sistema.

## Contexto académico

TaskFlow se desarrolla como Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma.

El proyecto integra conocimientos relacionados con:

- Programación en C#.
- Desarrollo de interfaces Windows Forms.
- Programación en Kotlin.
- Desarrollo de interfaces Android con Jetpack Compose.
- Acceso a datos mediante Entity Framework Core.
- Bases de datos relacionales SQL Server.
- Desarrollo de servicios REST.
- Autenticación y autorización.
- Arquitectura de aplicaciones.
- Control de versiones con Git.
- Análisis, diseño, implementación y pruebas de software.

El propósito es desarrollar una solución funcional que permita demostrar la aplicación práctica de los conocimientos adquiridos durante el ciclo formativo.
