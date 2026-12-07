# API Escolar

API REST desarrollada con ASP.NET Core y .NET 9 para gestionar usuarios, materias y tareas escolares.

## Características

- Registro de usuarios.
- Inicio de sesión mediante correo y contraseña.
- Autenticación mediante tokens JWT.
- Gestión de materias escolares.
- Gestión de tareas asociadas a cada materia.
- Filtrado de tareas por materia y estado.
- Validación de datos mediante Data Annotations.
- Persistencia de datos con Entity Framework Core y SQL Server.
- Documentación OpenAPI disponible en entorno de desarrollo.
- Separación de responsabilidades mediante controladores, servicios, DTOs y modelos.

## Tecnologías utilizadas

- C#
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server
- JWT Bearer Authentication
- OpenAPI
- ASP.NET Core Identity PasswordHasher

## Estructura del proyecto

```text
api-escolar/
├── Controllers/
│   ├── AuthController.cs
│   ├── MateriaController.cs
│   └── TareaController.cs
├── Data/
│   └── TareasEscolaresContext.cs
├── DTOs/
│   ├── Auth/
│   ├── Materia/
│   └── Tarea/
├── Enums/
├── Models/
├── Services/
│   ├── Interfaces/
│   ├── AuthService.cs
│   ├── MateriaService.cs
│   └── TareaService.cs
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

## Requisitos previos

- .NET SDK 9.
- SQL Server.
- Visual Studio 2022 o superior, o cualquier IDE compatible con .NET.
- Una base de datos denominada `TareasEscolaresDB`.

## Configuración

La aplicación utiliza una cadena de conexión SQL Server y parámetros para generar y validar tokens JWT.

En `appsettings.json` se configura la conexión a la base de datos:

```json
{
  "ConnectionStrings": {
	"TEConnection": "Server=SERVIDOR;Database=TareasEscolaresDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
	"Issuer": "api-escolar",
	"Audience": "api-escolar"
  }
}
```

La clave JWT debe tener como mínimo 32 bytes. Por seguridad, se recomienda configurarla mediante User Secrets:

```powershell
dotnet user-secrets set "Jwt:Key" "una-clave-secreta-de-al-menos-32-caracteres"
```

También puede configurarse mediante una variable de entorno:

```powershell
$env:Jwt__Key = "una-clave-secreta-de-al-menos-32-caracteres"
```

La cadena de conexión debe adaptarse al servidor SQL Server disponible en cada entorno.

## Ejecución del proyecto

Desde la carpeta del proyecto, ejecutar:

```powershell
dotnet restore
dotnet build
dotnet run
```

La API estará disponible en:

```text
http://localhost:5135
https://localhost:7103
```

En entorno de desarrollo, la especificación OpenAPI estará disponible en:

```text
https://localhost:7103/openapi/v1.json
```

## Autenticación

Los endpoints protegidos requieren un token JWT.

El token se obtiene mediante el endpoint de inicio de sesión:

```http
POST /api/auth/login
Content-Type: application/json
```

Ejemplo de solicitud:

```json
{
  "correo": "usuario@correo.com",
  "password": "Password123"
}
```

Después de obtener el token, debe enviarse en la cabecera HTTP:

```text
Authorization: Bearer <token>
```

## Endpoints disponibles

### Autenticación

| Método | Endpoint | Descripción | Autenticación |
|---|---|---|---|
| POST | `/api/auth/registro` | Registra un nuevo usuario | No |
| POST | `/api/auth/login` | Inicia sesión y devuelve un JWT | No |
| GET | `/api/auth/sesion` | Consulta la sesión actual | Sí |

### Materias

| Método | Endpoint | Descripción | Autenticación |
|---|---|---|---|
| GET | `/api/materia` | Obtiene las materias del usuario | Sí |
| GET | `/api/materia/{id}` | Obtiene una materia por su identificador | Sí |
| POST | `/api/materia` | Crea una nueva materia | Sí |
| PUT | `/api/materia/{id}` | Actualiza una materia | Sí |
| DELETE | `/api/materia/{id}` | Elimina una materia | Sí |

Ejemplo para crear una materia:

```http
POST /api/materia
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "nombre": "Matemáticas",
  "profesor": "Juan Pérez",
  "color": "#34618D"
}
```

### Tareas

| Método | Endpoint | Descripción | Autenticación |
|---|---|---|---|
| GET | `/api/tarea` | Obtiene las tareas del usuario | Sí |
| GET | `/api/tarea/{id}` | Obtiene una tarea por su identificador | Sí |
| POST | `/api/tarea` | Crea una tarea | Sí |
| PUT | `/api/tarea/{id}` | Actualiza una tarea | Sí |
| DELETE | `/api/tarea/{id}` | Elimina una tarea | Sí |

El listado de tareas permite aplicar filtros opcionales:

```http
GET /api/tarea?materiaId=1&estado=0
```

Los valores disponibles para el estado son:

| Valor | Estado |
|---:|---|
| 0 | Pendiente |
| 1 | EnProceso |
| 2 | Completada |

Los valores disponibles para la prioridad son:

| Valor | Prioridad |
|---:|---|
| 0 | Baja |
| 1 | Media |
| 2 | Alta |

Ejemplo para crear una tarea:

```http
POST /api/tarea
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "materiaId": 1,
  "titulo": "Resolver ejercicios",
  "descripcion": "Resolver los ejercicios de la unidad 3",
  "fechaEntrega": "2026-04-15T23:59:00Z",
  "prioridad": 2
}
```

## Reglas principales

- El correo electrónico debe ser válido y único.
- La contraseña debe tener entre 8 y 128 caracteres.
- Una tarea debe pertenecer a una materia del usuario autenticado.
- Un usuario solo puede consultar y modificar sus propias materias y tareas.
- El color de una materia debe utilizar el formato hexadecimal, por ejemplo `#34618D`.
- No se puede eliminar una materia que tenga tareas asociadas.
- Los endpoints de materias y tareas requieren autenticación JWT.

## Arquitectura

El proyecto utiliza una arquitectura organizada por responsabilidades:

- **Controllers:** reciben las solicitudes HTTP y devuelven las respuestas.
- **Services:** contienen la lógica de negocio.
- **Interfaces:** definen los contratos de los servicios.
- **DTOs:** controlan los datos de entrada y salida de la API.
- **Models:** representan las entidades de la base de datos.
- **Data:** contiene el contexto de Entity Framework Core.
- **Enums:** centralizan los estados y prioridades permitidos.
