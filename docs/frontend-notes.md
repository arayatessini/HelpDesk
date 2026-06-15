# Frontend Notes - HelpDesk

## Cómo correr el proyecto

Ejecuta los siguientes comandos en tu terminal para instalar las dependencias e iniciar el servidor de desarrollo:

```bash
npm install
ng serve
```

La aplicación queda disponible en: `http://localhost:4200`

---

## Estructura de carpetas

El proyecto sigue una arquitectura limpia basada en las mejores prácticas de Angular:

```text
src/app
├── core/
│   └── interceptors/
├── shared/
│   └── components/
└── features/
    └── tickets/
        ├── enums/
        ├── models/
        ├── pages/
        └── services/
```

---

## Decisiones técnicas

* **Arquitectura moderna**: se usó Angular con standalone components.
* **Comunicación HTTP**: se usó HttpClient para consumir la API.
* **Autenticación**: se implementó un interceptor para enviar el header `X-User`.
* **Seguridad y control**: se implementó un interceptor para centralizar errores HTTP.
* **Formularios**: se usaron Reactive Forms para manejar validaciones complejas.
* **Diseño visual**: se usó Bootstrap para asegurar responsive y una UI básica.

---

## Funcionalidades implementadas

### Gestión de tickets
* Listado completo de tickets.
* Filtros avanzados por estado y prioridad.
* Búsqueda por texto libre.
* Paginación procesada en el servidor (server-side).
* Creación de nuevos tickets.
* Vista de detalle de cada ticket.

### Comentarios e interacción
* Listado de comentarios por ticket.
* Opción para agregar nuevos comentarios.
* Flujo para cambio de estado del ticket.

### Experiencia de usuario (UX)
* Manejo visual de estados de carga (loading).
* Control y despliegue de errores en la interfaz.

---

## Mejoras futuras

* **Optimización de API**: agregar respuesta paginada desde el backend con `totalItems` y `totalPages`.
* **Rendimiento**: implementar caché de tickets para reducir llamadas repetidas al servidor.
* **Fluidez**: agregar actualizaciones optimistas (*optimistic updates*) para comentarios y cambios de estado.
