# HelpDesk API - Backend

##  Descripción

API REST desarrollada en .NET 8 para la gestión de tickets de soporte (HelpDesk). La solución permite crear, consultar, actualizar y administrar tickets de soporte, además de registrar comentarios asociados a cada ticket.

---

##  Tecnologías utilizadas

* **Framework:** .NET 8 (ASP.NET Core Web API)
* **ORM:** Entity Framework Core
* **Base de Datos:** SQL Server
* **Documentación:** Swagger

---

##  Requisitos

* Visual Studio 2022
* .NET 8 SDK
* SQL Server o SQL Server Express

---


##  Configuración

Modificar la cadena de conexión en `HelpDesk.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=HelpDeskDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

```

##  Instalación y ejecución

### 1. Restaurar dependencias

```powershell
dotnet restore
```

### 2. Configuración de puertos

La solución fue configurada para ejecutar la API en: https://localhost:7001 y permitir la comunicación directa con el frontend sin configuraciones adicionales.

Verificar en:  **HelpDesk.Api/Properties/launchSettings.json ***
la siguiente configuración: **"applicationUrl": "https://localhost:7001;http://localhost:5001"**

Si se modifica el puerto de la API, también deberá actualizarse la URL configurada en el frontend.

### 3. Crear base de datos

1. Abrir la **Package Manager Console**.
2. Configurar los proyectos de la siguiente manera:
   * **Default Project:** `HelpDesk.Infrastructure`
   * **Startup Project:** `HelpDesk.Api`
3. Ejecutar los siguientes comandos:

```powershell
Add-Migration InitialCreate
Update-Database
```

### 4. Ejecutar la aplicación

Desde la terminal:
```powershell
dotnet run --project HelpDesk.Api
```

O ejecutar directamente desde **Visual Studio** utilizando `HelpDesk.Api` como **Startup Project**.

---

##  Swagger

Una vez iniciada la aplicación, la documentación interactiva estará disponible en: `https://localhost:7001/swagger`

---


##  Autenticación simulada

Para simplificar el ejercicio no se implementó autenticación JWT. La API utiliza un **header personalizado**:

* **Header:** `X-User`
* **Ejemplo:** `X-User: 11111111-1111-1111-1111-111111111111`

Este valor representa el identificador del usuario que realiza la operación y se utiliza para completar automáticamente los campos:
* `CreatedBy` (en Ticket)
* `CreatedBy` (en Comment)

---

##  Arquitectura

La solución utiliza una arquitectura en capas para mantener una correcta separación de responsabilidades.

```text
HelpDesk.Api
│
├── Controllers
├── Middleware
└── Swagger

HelpDesk.Application
│
├── DTOs
├── Services
├── Interfaces
└── Exceptions

HelpDesk.Domain
│
├── Entities
└── Enums

HelpDesk.Infrastructure
│
├── Data
├── Repositories
└── Entity Configurations
```

### Responsabilidades

* **API:** Exposición de endpoints REST, configuración de Swagger, middleware global y manejo de solicitudes HTTP.
* **Application:** Implementación de casos de uso, servicios de negocio, DTOs y contratos.
* **Domain:** Definición de entidades, enums y reglas de negocio.
* **Infrastructure:** Persistencia de datos mediante Entity Framework Core y SQL Server.

---

##  Endpoints

###  Tickets

| Método | Endpoint | Descripción |
| :--- | :--- | :--- |
| **GET** | `/api/tickets` | Obtener tickets (Soporta filtros, búsqueda, paginación y ordenamiento) |
| **GET** | `/api/tickets/{id}` | Obtener un ticket por su identificador |
| **POST** | `/api/tickets` | Crear un nuevo ticket |
| **PUT** | `/api/tickets/{id}` | Actualizar un ticket existente |
| **PATCH** | `/api/tickets/{id}/status` | Cambiar el estado de un ticket |

#### Ejemplo de Body para Crear Ticket (`POST /api/tickets`)
```json
{
  "title": "No puedo iniciar sesión",
  "description": "Error al intentar acceder al sistema",
  "priority": 2
}
```

#### Ejemplo de Body para Cambiar Estado (`PATCH /api/tickets/{id}/status`)
```json
{
  "status": 1
}
```

###  Comentarios

| Método | Endpoint | Descripción |
| :--- | :--- | :--- |
| **GET** | `/api/tickets/{ticketId}/comments` | Obtener comentarios de un ticket |
| **POST** | `/api/tickets/{ticketId}/comments` | Agregar un comentario a un ticket |

#### Ejemplo de Body para Agregar Comentario (`POST /api/tickets/{ticketId}/comments`)
```json
{
  "text": "Se revisó el incidente y se encuentra en análisis."
}
```

---

##  Validaciones

### Ticket
* **Title:** Requerido, entre 5 y 120 caracteres.
* **Description:** Requerida, entre 10 y 2000 caracteres.
* **Priority:** Requerida.

### Comment
* **Text:** Requerido, entre 2 y 1000 caracteres.

---

##  Manejo de errores

La aplicación utiliza un middleware global para centralizar el tratamiento de excepciones.

### Códigos de respuesta HTTP

| Código | Estado | Descripción |
| :---: | :--- | :--- |
| **200** | OK | Consulta exitosa. |
| **201** | Created | Recurso creado correctamente. |
| **204** | No Content | Operación exitosa sin contenido de retorno. |
| **400** | Bad Request | Error de validación en los datos enviados. |
| **404** | Not Found | Recurso no encontrado. |
| **409** | Conflict | Conflicto con las reglas de negocio. |
| **500** | Internal Error | Error interno inesperado en el servidor. |

---

##  Reglas de negocio

### Cambio de estado
Se validan estrictamente las transiciones de estado permitidas.

* **Flujo válido:** `Open` -> `InProgress` -> `Resolved` -> `Closed`
* Cualquier transición fuera de este flujo retornará un error `409 Conflict`.

---

##  Logging

Se implementó logging estructurado mediante `ILogger` para registrar:
* Operaciones críticas del sistema.
* Cambios de estado en los tickets.
* Errores inesperados del servidor.

---

##  Mejoras futuras

* [ ] Implementación de autenticación JWT real.
* [ ] Pruebas unitarias con xUnit.
* [ ] Integración avanzada con Serilog.
* [ ] Inclusión de colección de Postman en el repositorio.
* [ ] Configuración de Pipeline CI/CD.


## Colección Postman

Se incluye una colección Postman para probar los endpoints principales.

Ubicación:

```text
docs/postman/HelpDesk_API.postman_collection.json