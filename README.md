# TASKFLOW

**Sistema multiplataforma para la gestión empresarial de tareas e incidencias.**

## Descripción

TaskFlow es un sistema de gestión orientado a empresas que permite organizar tareas e incidencias, facilitando la comunicación, la asignación de responsabilidades y el seguimiento del trabajo entre administradores y empleados.

Se desarrolla como **Trabajo de Fin de Ciclo del Ciclo Formativo de Grado Superior en Desarrollo de Aplicaciones Multiplataforma (DAM)**.

La solución utiliza una arquitectura **cliente-servidor** compuesta por una aplicación de escritorio para administradores, una aplicación Android para empleados, una API REST y una base de datos SQL Server. La API centraliza el acceso a los datos y las reglas de autenticación y autorización.

**Estado actual:** los cuatro componentes principales están implementados y se han probado sus funcionalidades esenciales. El proyecto se encuentra en fase de revisión, documentación y preparación de la entrega final.

## Objetivos del proyecto

- Centralizar la gestión de tareas e incidencias.
- Facilitar la asignación de responsabilidades y el seguimiento del trabajo.
- Diferenciar las operaciones disponibles según el rol del usuario.
- Proporcionar una aplicación Windows Forms para administradores.
- Proporcionar una aplicación Android para empleados.
- Sincronizar los datos a través de una API REST.
- Garantizar la integridad de la información mediante SQL Server.
- Aplicar autenticación JWT y autorización según roles y usuario autenticado.
- Desarrollar una solución modular que integre los conocimientos adquiridos durante el ciclo DAM.

## Tecnologías utilizadas

| Componente | Tecnologías |
| --- | --- |
| Base de datos | SQL Server, T-SQL, SQL Server Management Studio (SSMS) |
| API REST | C#, ASP.NET Core Web API, .NET 10, Entity Framework Core (Database-First), JWT |
| Aplicación de escritorio | C#, Windows Forms, HTTP, DataGridView |
| Aplicación Android | Kotlin, Jetpack Compose, Retrofit, OkHttp, Hilt, ViewModel, StateFlow, Navigation Compose |
| Acceso remoto para pruebas | Tailscale (red privada VPN) |
| Desarrollo y control de versiones | Visual Studio, Android Studio, Visual Studio Code, Git y GitHub |
| Documentación y diagramas | Microsoft Word, Markdown, diagrams.net |

## Arquitectura del sistema

```text
                 ┌─────────────────────────┐
                 │    SQL Server           │
                 │    TaskFlowDB           │
                 └────────────┬────────────┘
                              │
                 ┌────────────▼────────────┐
                 │ ASP.NET Core Web API    │
                 │ JWT · Reglas de acceso  │
                 │ Entity Framework Core   │
                 └────────────┬────────────┘
                              │ HTTP / HTTPS
                 ┌────────────┴────────────┐
                 │                         │
       ┌─────────▼─────────┐     ┌─────────▼─────────┐
       │ Windows Forms     │     │ Android           │
       │ Administradores   │     │ Empleados         │
       └───────────────────┘     └───────────────────┘
```

La API y la base de datos se ejecutan en el equipo servidor durante el desarrollo. Para las pruebas desde un teléfono fuera de la red local se ha utilizado **Tailscale**, evitando publicar directamente la API en Internet.

## Aplicaciones

### Aplicación de escritorio — Windows Forms

Desarrollada en **C# y Windows Forms**, está destinada a los administradores. Se comunica con la API mediante peticiones HTTP autenticadas con JWT.

**Funcionalidades implementadas:**

- Inicio de sesión con correo electrónico y contraseña.
- Gestión de sesión y token JWT.
- Consulta, creación, edición y desactivación de usuarios.
- Consulta, creación, edición y eliminación de tareas.
- Asignación de tareas a empleados y gestión de estados, prioridades y fechas.
- Consulta, creación, edición, resolución y eliminación de incidencias.
- Asignación de responsables y asociación opcional de incidencias a tareas.
- Búsqueda y filtrado de registros.
- Listados y estadísticas básicas en la interfaz principal.

La interfaz utiliza formularios, controles de usuario y tablas `DataGridView`. Las operaciones principales se han probado manualmente.

### Aplicación Android — Kotlin y Jetpack Compose

Aplicación destinada a empleados, desarrollada en **Kotlin y Jetpack Compose**. Utiliza **Retrofit y OkHttp** para consumir la API, **Hilt** para la inyección de dependencias, **ViewModel y StateFlow** para el estado de la interfaz y **Navigation Compose** para la navegación.

La estructura de código organiza las funcionalidades en paquetes `login`, `main`, `tareas`, `incidencias`, `perfil`, `di` y `ui.theme`, separando las capas `data`, `domain` y `ui` cuando corresponde.

**Inicio de sesión y navegación**

- Autenticación mediante correo electrónico y contraseña.
- Obtención y utilización del token JWT.
- Acceso a la pantalla principal y navegación entre tareas, incidencias y perfil.
- Mantenimiento de los datos del usuario durante la sesión actual.

No se ha incorporado persistencia de sesión mediante DataStore ni Room.

**Tareas**

- Consulta de tareas accesibles al empleado autenticado.
- Visualización del listado y del detalle de cada tarea.
- Consulta de título, descripción, estado, prioridad y demás información disponible.
- Actualización de los estados permitidos mediante la API.
- Ajustes visuales finales en el selector de estado para mejorar la legibilidad de las opciones.

**Incidencias**

- Consulta del listado y del detalle de incidencias accesibles al empleado.
- Creación de nuevas incidencias y selección de prioridad.
- Asociación a tareas cuando corresponde.
- Actualización y resolución de incidencias conforme a los permisos establecidos.
- Refresco de la información tras las operaciones.

**Fotografías de incidencias**

- Selección de fotografías desde el dispositivo.
- Vista previa antes del envío y posibilidad de cambiar o cancelar la selección.
- Subida de imágenes mediante peticiones multipart a la API.
- Almacenamiento de archivos en el servidor y de su referencia en SQL Server.
- Consulta de la fotografía asociada a una incidencia.
- Botón **Ver fotografía** disponible cuando existe una imagen adjunta.
- Opción de **guardar la fotografía** desde su visualización.
- Mejoras de colores, anchura y estados de los botones para facilitar su uso.

Las fotografías generadas durante las pruebas no deben incorporarse al repositorio Git.

**Mi perfil**

- Consulta del nombre, apellidos, correo electrónico, rol e identificador del empleado.
- Pantalla de solo lectura; la modificación de los datos corresponde al administrador.

La aplicación se ha probado en el emulador de Android Studio y se ha compartido una APK para realizar pruebas desde un dispositivo Android externo.

## Conectividad remota con Tailscale

Para comprobar el funcionamiento de la aplicación Android fuera de la red local, se ha utilizado **Tailscale**, una solución de conectividad privada basada en WireGuard.

**Escenario de pruebas:**

1. El equipo que aloja la API REST y SQL Server se conecta a una red privada de Tailscale.
2. El dispositivo Android de pruebas se incorpora a la red privada mediante Tailscale, con los permisos de acceso correspondientes.
3. La aplicación Android se configura para acceder a la API mediante una dirección accesible desde esa red privada.
4. La API procesa las peticiones y accede a SQL Server desde el equipo servidor.
5. Se comprueba el acceso a las funcionalidades de TaskFlow desde el dispositivo móvil.

Esta solución permite realizar pruebas remotas sin abrir puertos del router ni exponer públicamente el servidor. **Tailscale no sustituye la autenticación JWT ni la autorización de la API.**

**Consideraciones:**

- El equipo servidor debe estar encendido, con la API iniciada y con acceso a la base de datos.
- El teléfono debe disponer de conexión de datos o Wi-Fi y estar conectado a Tailscale.
- La configuración de red, el firewall y la URL de la API deben permitir la comunicación.
- Las direcciones privadas, claves, tokens y credenciales reales no se publican en este repositorio.
- La APK es una aplicación **Android**; no se puede instalar directamente en iOS.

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
├── 06_Diagramas/
├── 07_Pruebas/
├── 08_Memoria_TFG/
├── README.md
└── .gitignore
```

La aplicación Windows Forms se encuentra dentro de la solución .NET de `03_API/TaskFlow/`. Algunas carpetas se reservaron para organizar las fases y la documentación del proyecto; su contenido puede variar respecto al esquema mostrado.

## Estado del proyecto

**Última actualización: 23 de noviembre de 2026.**  
**Fase actual: cierre técnico, revisión de la memoria y preparación de la entrega.**  
**Fecha límite prevista: 30 de noviembre de 2026.**

### Análisis y diseño

- [x] Análisis funcional y validación de la propuesta por el profesorado.
- [x] Definición de objetivos, alcance, usuarios y roles.
- [x] Diseño del modelo de datos y diagrama entidad-relación.
- [x] Definición de la arquitectura cliente-servidor.

### Base de datos

- [x] Creación de `TaskFlowDB` en SQL Server.
- [x] Tablas `Usuario`, `Tarea` e `Incidencia`.
- [x] Claves primarias, foráneas y restricciones de integridad.
- [x] Pruebas de inserción, unicidad y validación.
- [x] Versionado de scripts SQL.

### API REST

- [x] Creación de la solución ASP.NET Core.
- [x] Configuración de Entity Framework Core con enfoque Database-First.
- [x] Endpoints de usuarios, tareas e incidencias.
- [x] Autenticación JWT y autorización por roles.
- [x] Restricciones según usuario autenticado.
- [x] Actualización de tareas y resolución de incidencias.
- [x] Endpoints de subida y consulta de fotografías.
- [x] Pruebas HTTP manuales de las operaciones principales.

### Aplicación Windows Forms

- [x] Inicio de sesión y gestión de token JWT.
- [x] Gestión de usuarios.
- [x] Gestión de tareas y asignaciones.
- [x] Gestión y resolución de incidencias.
- [x] Búsquedas, filtros y actualización de listados.
- [x] Pantalla principal y estadísticas básicas.
- [x] Pruebas manuales de las operaciones principales.

### Aplicación Android

- [x] Creación del proyecto y organización inicial.
- [x] Navegación e inicio de sesión con JWT.
- [x] Listado, detalle y cambio de estado de tareas.
- [x] Listado, creación, detalle y resolución de incidencias.
- [x] Selección, previsualización, subida y consulta de fotografías.
- [x] Opción de guardar fotografías desde su visualización.
- [x] Pantalla Mi perfil de solo lectura.
- [x] Ajustes visuales de botones y selector de estados.
- [x] Pruebas manuales en el emulador.
- [x] Generación y compartición de APK para pruebas externas.

### Conectividad e integración

- [x] Configuración de conectividad privada con Tailscale para pruebas remotas.
- [x] Incorporación de un dispositivo Android externo al escenario de pruebas.
- [ ] Documentar y verificar una batería final de pruebas extremo a extremo desde red externa.
- [ ] Revisar casos de error, validaciones y permisos de todos los roles.
- [ ] Verificar el comportamiento al perder conectividad con la API.

### Documentación y entrega

- [x] Elaboración de la memoria del TFG en Word.
- [x] Incorporación de capturas de las aplicaciones, arquitectura y entorno de desarrollo.
- [x] Revisión visual de capturas y corrección del indicador de mayúsculas superpuesto.
- [x] Actualización del README con el estado de cierre del proyecto.
- [ ] Revisión final de ortografía, índice, pies de figura y paginación de la memoria.
- [ ] Revisión final de configuración, seguridad y archivos del repositorio.
- [ ] Preparar la demostración del sistema.
- [ ] Realizar el commit final y comprobar la sincronización con GitHub.
- [ ] Preparar y efectuar la entrega académica.

## Pruebas y validación

Las pruebas realizadas durante el desarrollo han sido principalmente **manuales**. No se presenta una batería automatizada de pruebas como parte del alcance implementado.

| Componente | Comprobaciones realizadas |
| --- | --- |
| SQL Server | Integridad referencial, campos obligatorios, correo único, estados y prioridades válidos, condiciones de resolución |
| API REST | Endpoints, autenticación, autorización, respuestas HTTP, restricciones de acceso y gestión de fotografías |
| Windows Forms | Inicio de sesión, consultas, altas, modificaciones, bajas, filtros, listados y resolución de incidencias |
| Android | Inicio de sesión, navegación, tareas, incidencias, fotografías y perfil |
| Conectividad | Configuración de acceso remoto mediante Tailscale y preparación de pruebas con una APK en dispositivo externo |

**Pendiente de cierre:** documentar los resultados de una comprobación integral final que abarque los dos clientes, la API, SQL Server y el acceso remoto, incluyendo errores de conexión y permisos.

## Seguridad

### Medidas implementadas

- Contraseñas almacenadas mediante hash.
- Autenticación basada en JWT.
- Autorización por roles y restricciones según el usuario autenticado.
- Validación de datos desde la API.
- Restricciones de integridad en SQL Server.
- Gestión de la clave JWT mediante User Secrets durante el desarrollo.
- Conectividad privada mediante Tailscale para las pruebas remotas.

### Comprobaciones antes de la entrega

- [ ] Confirmar que no se incluyen contraseñas, cadenas de conexión con credenciales, claves JWT ni tokens de Tailscale.
- [ ] Revisar `appsettings`, configuración Android y archivos ignorados por Git.
- [ ] Evitar incorporar imágenes de prueba, bases de datos locales, archivos temporales o compilaciones innecesarias.
- [ ] Verificar mensajes de error y permisos en los flujos principales.

La solución se ha desarrollado con fines académicos; su despliegue en producción requeriría revisiones adicionales de seguridad, configuración y operación.

## Documentación

El proyecto dispone de documentación de análisis, diseño, implementación y pruebas. Entre los recursos del repositorio se encuentran:

- `01_Documentacion/TaskFlow_Modelo_Datos_v0.1.md`: modelo conceptual inicial.
- `06_Diagramas/TaskFlow_Modelo_ER.drawio`: diagrama entidad-relación editable.
- `02_BaseDatos/01_Crear_BaseDatos.sql`: creación de la base de datos.
- `02_BaseDatos/02_Crear_Tablas.sql`: definición de tablas y restricciones.
- `02_BaseDatos/03_Pruebas_BaseDatos.sql`: pruebas de integridad.
- `08_Memoria_TFG/`: ubicación prevista para la memoria final y materiales asociados, según la organización del repositorio.

La **memoria del TFG** se ha redactado en Microsoft Word e incorpora explicaciones de arquitectura, base de datos, API, Windows Forms, Android, conectividad y capturas reales del proyecto. Se encuentra en fase de revisión final previa a su entrega.

## Requisitos generales para ejecutar el sistema

1. Disponer de SQL Server con la base de datos `TaskFlowDB` creada a partir de los scripts del repositorio.
2. Configurar de forma local la conexión de la API a SQL Server y los secretos necesarios, sin subirlos a Git.
3. Iniciar la API ASP.NET Core y comprobar su disponibilidad.
4. Ejecutar el cliente Windows Forms o configurar e instalar la aplicación Android con una URL de API accesible.
5. Para conexiones remotas de prueba, conectar el servidor y el dispositivo Android a la red privada de Tailscale y verificar la comunicación.
6. Iniciar sesión con usuarios de prueba autorizados.

Los detalles concretos de direcciones, puertos, cuentas y secretos dependen del entorno de ejecución y no se incluyen en este README.

## Versionado

El proyecto utiliza **Git y GitHub**, con un repositorio privado durante el desarrollo. Los avances se registran mediante commits descriptivos.

Antes del commit de cierre se comprobarán los archivos modificados, la exclusión de datos sensibles y la presencia de la versión definitiva de la memoria.

## Próximos pasos

1. Revisar la memoria final en Word: índice, figuras, paginación y ortografía.
2. Completar y documentar las pruebas integrales pendientes.
3. Revisar la seguridad y el contenido del repositorio.
4. Preparar una demostración breve de los flujos principales.
5. Realizar el commit de cierre y subir los cambios a GitHub.
6. Entregar el proyecto y la memoria antes del **30 de noviembre de 2026**.

## Contexto académico

TaskFlow integra conocimientos de programación en C# y Kotlin, interfaces Windows Forms y Jetpack Compose, acceso a datos con Entity Framework Core, bases de datos SQL Server, servicios REST, autenticación, arquitectura de software, redes, control de versiones y documentación técnica.

Su propósito es demostrar mediante una solución funcional la aplicación práctica de los conocimientos adquiridos durante el ciclo formativo de **Desarrollo de Aplicaciones Multiplataforma**.
