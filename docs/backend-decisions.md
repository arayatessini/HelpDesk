# Backend Decisions - HelpDesk

## 1. Arquitectura en capas

Se utilizó una arquitectura en capas compuesta por:

* API
* Application
* Domain
* Infrastructure

Esta estructura permite separar responsabilidades, mantener un bajo acoplamiento entre componentes y facilitar la mantenibilidad de la solución.

Se optó por una arquitectura en capas tradicional en lugar de Clean Architecture o CQRS para mantener la complejidad alineada con el alcance de la prueba técnica.

---

## 2. Uso de DTOs

Los endpoints utilizan DTOs para las operaciones de entrada y salida.

Esta decisión evita exponer directamente las entidades de dominio y ayuda a prevenir problemas de overposting, permitiendo controlar explícitamente qué propiedades pueden ser modificadas por el cliente.

---

## 3. Persistencia con Entity Framework Core

Se seleccionó Entity Framework Core como ORM principal para simplificar la persistencia de datos y el manejo de migraciones.

Como trade-off, EF Core agrega una capa de abstracción sobre SQL Server, pero reduce significativamente el código necesario para operaciones CRUD y consultas comunes.

---

## 4. SQL Server como motor de base de datos

Se utilizó SQL Server por ser una tecnología ampliamente utilizada en entornos corporativos y por encontrarse explícitamente considerada dentro de los requisitos de la prueba.

La solución utiliza migraciones para la creación y evolución del esquema de datos.

---

## 5. Manejo global de excepciones

Se implementó un middleware global para centralizar el manejo de errores.

Esta decisión permite entregar respuestas consistentes para los códigos:

* 400 Bad Request
* 404 Not Found
* 409 Conflict
* 500 Internal Server Error

Además evita repetir lógica de manejo de errores en los controladores.

---

## 6. Simulación de autenticación mediante X-User

En lugar de implementar autenticación JWT completa, se utilizó un header personalizado denominado:

```http
X-User
```

Esta aproximación permite simular la identidad del usuario que ejecuta la operación y mantener la solución preparada para una futura integración con mecanismos reales de autenticación.

---

## 7. Logging estructurado

Se utilizó ILogger para registrar operaciones relevantes y errores inesperados.

Esta decisión permite mejorar la trazabilidad de las solicitudes y facilitar el diagnóstico de problemas sin incorporar herramientas externas adicionales.

---

## 8. Swagger

Se incorporó Swagger para documentar los endpoints disponibles, los códigos de respuesta y los contratos expuestos por la API.

Esta decisión facilita la validación funcional y simplifica el proceso de revisión de la solución.

---

## 9. Configuración de relaciones sin Cascade Delete

Las relaciones entre User, Ticket y Comment fueron configuradas utilizando DeleteBehavior.NoAction.

Esta decisión evita conflictos de múltiples rutas de cascada en SQL Server y permite controlar explícitamente el comportamiento de eliminación desde la lógica de negocio.

---

## 10. Validación de transiciones de estado

La actualización de estado de un ticket incorpora validaciones de negocio para evitar transiciones inválidas.

Por ejemplo:

```text
Open -> InProgress
InProgress -> Resolved
Resolved -> Closed
```

Las transiciones no permitidas generan una respuesta HTTP 409 Conflict, garantizando consistencia en el flujo de estados del ticket.