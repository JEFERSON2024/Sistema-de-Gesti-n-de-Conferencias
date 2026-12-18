# Sistema de Gestión de Conferencias

Aplicación web académica desarrollada con **ASP.NET Core MVC (.NET 8), C#, Entity Framework Core y SQLite**. Permite administrar conferencias, asistentes e inscripciones.

## Funcionalidades

- Conferencias: crear, listar, editar y eliminar (CRUD).
- Asistentes: crear, listar, editar y eliminar (CRUD).
- Inscripciones: registrar la participación de un asistente en una conferencia y cancelar inscripciones.
- Validación de campos obligatorios, formato de correo y correo electrónico único.
- Prevención de inscripciones duplicadas para la misma conferencia y asistente.
- Panel principal con indicadores y próximas conferencias.
- Base de datos SQLite creada automáticamente al iniciar la aplicación.

## Requisitos

- Windows 10/11 (o sistema compatible con .NET 8).
- .NET 8 SDK instalado.
- Visual Studio Code (recomendado) o Visual Studio.
- Conexión a internet la primera vez para descargar el paquete NuGet de Entity Framework Core SQLite.

## Ejecutar en Visual Studio Code (Windows)

1. Extrae `GestionConferencias.zip` en una carpeta, por ejemplo `Documentos`.
2. Abre Visual Studio Code.
3. Selecciona **Archivo > Abrir carpeta** y abre la carpeta `GestionConferencias` (la que contiene `GestionConferencias.csproj`).
4. Abre **Terminal > Nuevo terminal**.
5. Comprueba que .NET 8 está instalado:

   ```powershell
   dotnet --version
   ```

   Debe mostrar una versión `8.0.xxx`.

6. Restaura las dependencias:

   ```powershell
   dotnet restore
   ```

7. Ejecuta el proyecto:

   ```powershell
   dotnet run
   ```

8. Abre en el navegador: **http://localhost:5080**. Si la terminal muestra otra dirección `Now listening on`, abre esa dirección.

> También puedes ejecutar `dotnet run --urls http://localhost:5080` si deseas fijar el puerto.

## Base de datos y tablas

La base de datos se llama `conferencias.db` y se crea automáticamente en la carpeta del proyecto al iniciar por primera vez. No necesitas instalar SQL Server, MySQL ni crear manualmente la base.

### Tabla Conferencias

| Campo | Tipo | Descripción |
|---|---|---|
| conferencia_id | INTEGER | Clave primaria autoincremental |
| nombre | TEXT | Nombre de la conferencia (obligatorio) |
| fecha | TEXT | Fecha del evento (obligatoria) |
| ubicacion | TEXT | Lugar del evento (obligatorio) |
| descripcion | TEXT | Descripción del evento |

### Tabla Asistentes

| Campo | Tipo | Descripción |
|---|---|---|
| asistente_id | INTEGER | Clave primaria autoincremental |
| nombre | TEXT | Nombres (obligatorio) |
| apellido | TEXT | Apellidos (obligatorio) |
| email | TEXT | Correo válido y único (obligatorio) |
| telefono | TEXT | Teléfono de contacto |

### Tabla Inscripciones (relación adicional)

| Campo | Tipo | Descripción |
|---|---|---|
| inscripcion_id | INTEGER | Clave primaria |
| conferencia_id | INTEGER | FK a Conferencias |
| asistente_id | INTEGER | FK a Asistentes |
| fecha_registro | TEXT | Fecha y hora de registro |

La tabla adicional es necesaria porque un asistente puede inscribirse en varias conferencias y una conferencia puede tener varios asistentes (relación muchos a muchos). Se impide repetir la misma inscripción.

## Prueba rápida recomendada

1. Registra una conferencia con nombre, fecha y ubicación.
2. Registra un asistente con nombre, apellido y correo.
3. Entra en **Inscripciones > Nueva inscripción** y relaciona ambos registros.
4. Verifica que aparezca en la lista y que el contador del panel se actualice.
5. Prueba editar los datos y cancelar la inscripción.

## Estructura del proyecto

```text
GestionConferencias/
├── Controllers/          # Controladores MVC
├── Data/                 # Contexto Entity Framework
├── Models/               # Entidades y validaciones
├── Properties/           # Configuración de ejecución
├── Views/                # Vistas Razor
├── wwwroot/css/          # Estilos de la aplicación
├── Program.cs
├── appsettings.json
└── GestionConferencias.csproj
```

## Notas

- La base de datos se crea al ejecutar el proyecto por primera vez. No borres `conferencias.db` si deseas conservar los registros.
- Para reiniciar los datos de demostración, detén la aplicación y elimina `conferencias.db`; se creará una base vacía al iniciar de nuevo.
- Este proyecto es una base académica local. Para producción se deben añadir autenticación, autorización, copias de seguridad y despliegue seguro.
