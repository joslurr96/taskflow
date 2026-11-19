# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema de gestión orientado a empresas que permite organizar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

El proyecto se desarrolla como Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM).

El objetivo es desarrollar una solución multiplataforma compuesta por dos aplicaciones cliente, una API REST y una base de datos centralizada.

La solución sigue una arquitectura cliente-servidor que permite compartir la información entre las aplicaciones y mantener centralizadas las operaciones de acceso a datos, autenticación y autorización.

Actualmente están implementadas la base de datos, la API REST, la aplicación de escritorio Windows Forms y la aplicación Android para empleados. Las funcionalidades principales de ambos clientes se han probado manualmente y se encuentra pendiente la revisión integral y la documentación final.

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

La aplicación Android está desarrollada en **Kotlin y Jetpack Compose** y constituye el cliente móvil de TaskFlow para los empleados. Se comunica con la API REST de ASP.NET Core y utiliza el token JWT obtenido en el inicio de sesión para realizar peticiones autenticadas.

### Arquitectura y organización

El proyecto Android está situado en `04_Android/` y organiza las funcionalidades por paquetes, separando cuando corresponde las capas `data`, `domain` y `ui`.

- `login`: autenticación, DTOs, repositorio, caso de uso y pantalla de inicio de sesión.
- `main`: pantalla principal con acceso a las funcionalidades del empleado.
- `tareas`: consulta de tareas, detalle y actualización de estado.
- `incidencias`: listado, detalle, creación, resolución y gestión de fotografías.
- `perfil`: consulta de los datos del usuario autenticado.
- `di`: configuración de dependencias mediante Hilt.
- `ui.theme`: configuración del tema visual de Jetpack Compose.

Se utilizan **Retrofit y OkHttp** para la comunicación HTTP, **ViewModel y StateFlow** para gestionar el estado de las pantallas, **Hilt** para la inyección de dependencias y **Navigation Compose** para la navegación.

### Inicio de sesión y navegación

- Pantalla de acceso con correo electrónico y contraseña.
- Validación de credenciales mediante la API REST.
- Recepción de la información básica del usuario y del token JWT.
- Navegación a la pantalla principal después de iniciar sesión.
- Utilización del token en las peticiones protegidas.
- Navegación entre inicio, tareas, incidencias y perfil.

Los datos del usuario autenticado se mantienen en el estado de la aplicación durante la sesión actual. No se ha incorporado persistencia de sesión mediante DataStore ni Room.

### Gestión de tareas

- Consulta de las tareas accesibles al empleado autenticado.
- Visualización del listado de tareas.
- Consulta de los detalles de una tarea.
- Visualización de información como título, descripción, estado y prioridad.
- Actualización del estado de las tareas permitidas.
- Comunicación con la API para consultar y guardar los cambios.

### Gestión de incidencias

- Consulta del listado de incidencias accesibles al empleado.
- Visualización de los detalles de una incidencia.
- Registro de nuevas incidencias con sus datos principales.
- Selección de prioridad y asociación a tareas cuando corresponde.
- Consulta y actualización de información conforme a los permisos establecidos.
- Resolución de incidencias autorizadas.
- Actualización de los datos mostrados después de las operaciones.

### Fotografías de incidencias

Se ha incorporado la posibilidad de adjuntar fotografías a las incidencias desde Android.

- Selección de una imagen desde el dispositivo.
- Vista previa de la imagen seleccionada antes de guardarla.
- Posibilidad de cambiar o cancelar la selección.
- Envío de la fotografía a la API mediante una petición multipart.
- Almacenamiento del archivo en el servidor y de su referencia en SQL Server.
- Consulta y visualización de la fotografía asociada a una incidencia.

La API dispone de endpoints específicos para subir y consultar fotografías. Los archivos generados durante las pruebas se almacenan fuera del control de versiones y no deben incorporarse al repositorio.

### Mi perfil

Se ha implementado la pantalla **Mi perfil**, accesible desde la pantalla principal.

Permite consultar:

- Nombre.
- Apellidos.
- Correo electrónico.
- Rol.
- Identificador del usuario.

La información se obtiene de los datos del usuario autenticado recibidos durante el inicio de sesión. La pantalla es de **solo lectura**: la modificación de los datos personales y laborales corresponde al administrador mediante Windows Forms.

### Pruebas realizadas

Durante el desarrollo se han realizado pruebas manuales en el emulador de Android Studio para comprobar:

- Inicio de sesión y acceso a la pantalla principal.
- Navegación entre pantallas.
- Consulta y detalle de tareas.
- Actualización de estados de tareas.
- Consulta, creación y detalle de incidencias.
- Subida, previsualización y consulta de fotografías.
- Visualización de los datos de Mi perfil.
- Comunicación entre Android, la API REST y SQL Server.

La implementación funcional principal de Android se considera completada. Quedan pendientes las pruebas integrales finales, la revisión de errores y seguridad y la documentación de resultados.

## Estructura del repositorio

```text

TASKFLOW/

│

├── 01_Documentacion/

│

├── 02_BaseDatos/

│   ├── 01_Crear_BaseDatos.sql

│   ├── 02_Crear_Tablas.sql

│   └── 03_Pruebas_BaseDatos.sql

│

├── 03_API/

│   └── TaskFlow/

│       ├── TaskFlow.Api/

│       ├── TaskFlow.Core/

│       ├── TaskFlow.Data/

│       └── TaskFlow.Desktop/

│           ├── DTOs/

│           ├── Forms/

│           └── UserControls/

│

├── 04_Android/
│   ├── app/
│   │   └── src/main/java/com/taskflow/android/
│   │       ├── login/
│   │       ├── main/
│   │       ├── tareas/
│   │       ├── incidencias/
│   │       ├── perfil/
│   │       ├── di/
│   │       └── ui/theme/
│   ├── gradle/
│   └── settings.gradle.kts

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

**Fecha de actualización: 19 de noviembre de 2026.**

**Fase actual: integración, revisión final, pruebas y documentación del sistema.**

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
- [x] Endpoints para subir y consultar fotografías de incidencias.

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
- [x] Pantalla principal de inicio con información resumida.

#### Aplicación Android

- [x] Crear y configurar el proyecto Android.
- [x] Definir la estructura inicial de la aplicación.
- [x] Implementar la navegación entre pantallas.
- [x] Diseñar la pantalla de inicio de sesión.
- [x] Conectar Android con la API REST.
- [x] Implementar autenticación JWT.
- [x] Gestionar el usuario autenticado durante la sesión.
- [x] Mostrar tareas asignadas.
- [x] Mostrar detalles de las tareas.
- [x] Permitir actualizar estados de tareas.
- [x] Mostrar incidencias accesibles.
- [x] Implementar registro de incidencias.
- [x] Implementar resolución de incidencias.
- [x] Integrar fotografías de incidencias.
- [x] Implementar previsualización y consulta de fotografías.
- [x] Implementar pantalla Mi perfil de solo lectura.
- [x] Realizar pruebas manuales de las funcionalidades principales en el emulador.

### Fases pendientes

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

### Aplicación Android

Se comprueba:

- Inicio de sesión y navegación.
- Consulta de tareas y actualización de estados.
- Consulta y registro de incidencias.
- Subida y visualización de fotografías.
- Visualización del perfil del empleado.
- Comunicación con la API REST y SQL Server.

### Pruebas pendientes

Quedan pendientes las pruebas integrales finales de los dos clientes con la API, la revisión de permisos y la validación final del sistema completo.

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

La implementación principal de la aplicación Android está completada. La siguiente fase se centrará en cerrar el proyecto y preparar su entrega.

1. Revisar las validaciones, la autorización y la seguridad de los endpoints.
2. Ejecutar pruebas integrales entre Windows Forms, Android, API REST y SQL Server.
3. Comprobar la gestión de errores y corregir los defectos detectados.
4. Revisar las interfaces y recopilar capturas para la memoria.
5. Documentar la arquitectura, las funcionalidades y los resultados de las pruebas.
6. Revisar el repositorio y preparar la demostración y entrega final.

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
