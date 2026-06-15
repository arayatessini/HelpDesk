# Frontend - HelpDesk

## Descripción

Aplicación web desarrollada con Angular para la gestión de tickets de soporte. El sistema interactúa con la API de HelpDesk para proporcionar una interfaz de usuario fluida y reactiva.

La aplicación permite realizar las siguientes acciones:
* Visualizar listados de tickets con paginación dinámica.
* Filtrar resultados por estado y nivel de prioridad.
* Buscar tickets mediante coincidencias de texto.
* Crear nuevos tickets de soporte con validaciones en tiempo real.
* Consultar el detalle completo de un ticket.
* Registrar comentarios asociados a cada ticket.
* Modificar el estado de los tickets según el flujo de negocio.

---

## Tecnologías utilizadas

* **Framework:** Angular 21
* **Lenguaje:** TypeScript
* **Gestión de flujos:** RxJS
* **Estilos y Maquetación:** Bootstrap 5

---

## Requisitos

Es necesario tener instalado Node.js y Angular CLI globalmente en el sistema. Puedes comprobar tus versiones locales con los siguientes comandos:

```bash
node -v
npm -v
ng version
```

---

## Instalación

1. Navegar a la carpeta raíz del proyecto de frontend:
```bash
cd frontend
```

2. Instalar las dependencias del proyecto:
```bash
npm install
```

---

## Ejecución

Para iniciar el servidor de desarrollo, ejecuta el siguiente comando en la terminal:

```bash
ng serve
```

Una vez compilada la aplicación, abre tu navegador e ingresa a: `http://localhost:4200`

---

## Configuración

El frontend está configurado para consumir la API HelpDesk en:

```text
https://localhost:7001/api
```

La URL base puede modificarse en:

```text
src/environments/environment.development.ts
```

Configuración utilizada para el desarrollo del ejercicio:

```typescript
  export const environment = {
    production: false,
    apiUrl: 'https://localhost:7001/api'
  };
```

Nota: Si la API se ejecuta en un puerto diferente, actualizar el valor de apiUrl antes de iniciar la aplicación.


---

## Estructura de carpetas

El proyecto sigue una estructura modular orientada a mantener una separación limpia de componentes comunes y características de negocio:

```text
src/app
├── core
│   └── interceptors
├── shared
│   └── components
└── features
    └── tickets
        ├── enums
        ├── models
        ├── pages
        └── services
```

## Nota sobre carpeta shared

Se mantiene la carpeta `shared/` dentro de la estructura del frontend para componentes reutilizables futuros.
Esta decisión mantiene una estructura escalable sin agregar complejidad innecesaria en esta etapa del ejercicio.

---

## Funcionalidades detalladas

### Listado de Tickets
* Consumo asíncrono del listado de tickets desde la API.
* Búsqueda por texto y filtros combinados (estado y prioridad).
* Paginación en el lado del cliente con selector de registros por página.

### Creación de Tickets
* Implementación mediante formularios reactivos (`ReactiveFormsModule`).
* Validaciones estrictas de obligatoriedad y límites de longitud en los campos.
* Mensajes de error contextuales y amigables para el usuario.

### Detalle de Ticket
* Vista extendida con la información detallada del ticket seleccionado.
* Historial cronológico de comentarios.
* Formulario rápido para añadir nuevos comentarios y actualización inmediata del flujo.
* Control de transiciones para el cambio de estado del ticket.

---

## Características técnicas avanzadas

### Manejo de errores e interfaz
* Control visual de estados de carga (spinners/loaders) durante las peticiones HTTP.
* Captura centralizada de excepciones para mostrar alertas claras ante fallos del servidor.

### Interceptor HTTP y Trazabilidad
Se incluye un interceptor global que inyecta automáticamente el encabezado personalizado en cada petición saliente:

* **Header:** `X-User`

Este identificador simula la identidad del usuario actual, permitiendo que la API registre correctamente las auditorías de creación y modificación.

### Diseño adaptativo
La interfaz se construyó utilizando el sistema de grillas y componentes nativos de Bootstrap 5, lo que garantiza una experiencia totalmente fluida tanto en dispositivos móviles como en pantallas de escritorio.

---

## Mejoras futuras

* [ ] Consumir la paginación directamente desde el backend para optimizar el volumen de datos transferidos.
* [ ] Implementar un servicio de caché de consultas para mitigar peticiones duplicadas.
* [ ] Agregar actualizaciones optimistas (*optimistic updates*) en comentarios y cambios de estado para mejorar la percepción de velocidad.
* [ ] Desarrollar la suite de pruebas unitarias y de integración utilizando la configuración por defecto de Angular.
* [ ] Reemplazar las alertas nativas por notificaciones visuales emergentes no bloqueantes (toasts).
