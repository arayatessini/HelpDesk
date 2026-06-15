# HelpDesk - Prueba Técnica

## Descripción

Solución robusta desarrollada para la gestión eficiente de tickets de soporte (**HelpDesk**). 

El proyecto contempla de manera integral:
* **Backend:** API REST robusta desarrollada en `.NET 8`.
* **Frontend:** Interfaz de usuario moderna desarrollada en `Angular`.
* **Base de datos:** Diseño modular y consultas optimizadas en `SQL Server`.
* **Arquitectura:** Documentación técnica detallada y registro de decisiones de diseño.

---

## Estructura del Proyecto

```text
/
├── backend      # API REST y lógica de negocio (.NET 8)
├── frontend     # Aplicación de cliente (Angular)
├── db           # Scripts de base de datos y modelado
├── docs         # Documentación de arquitectura y pruebas
└── README.md    # Guía general de la solución
```

### Backend
Contiene la API REST desarrollada en `.NET 8` utilizando una **Arquitectura en Capas** para desacoplar la lógica.

```text
backend/
├── HelpDesk.Api             # Capa de presentación (Controladores y Configuración)
├── HelpDesk.Application     # Capa de aplicación (Casos de uso y Reglas de negocio)
├── HelpDesk.Domain          # Capa de dominio (Entidades e Interfaces)
└── HelpDesk.Infrastructure  # Capa de infraestructura (Persistencia y Servicios externos)
```

> **Documentación detallada:** Revisa el archivo en `backend/README.md`

---

### Frontend
Aplicación SPA construida en `Angular` para la gestión, visualización y flujo de los tickets.

```text
frontend/
└── ... (Estructura estándar de Angular)
```

> **Documentación detallada:** Revisa el archivo en `frontend/README.md`

---

### Base de Datos
Scripts estructurados en `SQL` utilizados para el modelado relacional y las consultas requeridas por la prueba.

```text
db/
├── modelo-logico.png      # Diagrama Entidad-Relación
├── scripts-ddl.sql        # Creación de tablas y restricciones
└── consultas-prueba.sql   # Queries complejas solicitadas
```

**Incluye:**
* Modelo lógico detallado
* Scripts DDL limpios
* Consultas SQL optimizadas
* Consideraciones clave de rendimiento e indexación

---

### Documentación Complementaria
Registros y archivos adicionales que sustentan la solución técnica.

```text
docs/
├── backend-decisions.md   # Justificación de patrones y arquitectura
├── frontend-notes.md      # Decisiones de UI y estado de la app
└── postman/               # Colección de endpoints lista para importar
```

---

## Tecnologías Utilizadas

### Backend
* `.NET 8` | `ASP.NET Core Web API`
* `Entity Framework Core` (ORM)
* `SQL Server` (Motor de BD)
* `Swagger / OpenAPI` (Documentación de API)

### Frontend
* `Angular 17+` | `TypeScript`
* `RxJS` (Gestión de flujos asíncronos)
* `Bootstrap` (Estilos y diseño responsivo)

### Base de Datos
* `SQL Server`

---

## Requisitos del Sistema

| Componente | Herramientas / Requisitos |
| :--- | :--- |
| **Backend** | `.NET 8 SDK` • `SQL Server / SQL Express / LocalDB` • `Visual Studio 2022` |
| **Frontend** | `Node.js (LTS)` • `Angular CLI` |

---

## Ejecución Rápida

### 1. Base de Datos
1. Configurar la cadena de conexión (`ConnectionString`) en el archivo:
   `backend/HelpDesk.Api/appsettings.json`

2. Ejecutar las migraciones desde la *Consola de Administrador de Paquetes*:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

> **Nota:** Opcionalmente puedes ejecutar los scripts ubicados en `db/` para cargar información base y datos de prueba de forma manual.

---

### 2. Backend
Abrir la solución con tu IDE de preferencia y ejecutar el proyecto de inicio:
`HelpDesk.Api`

*La API se encuentra configurada para ejecutarse automáticamente.*
