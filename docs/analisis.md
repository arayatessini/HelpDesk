# A) Requerimientos

## Requerimientos funcionales
1. El sistema debe permitir que los operadores creen incidencias asociadas a una entrega fallida.
2. El sistema debe permitir consultar el listado de incidencias con filtros por estado, prioridad, responsable y fecha de creación.
3. El sistema debe permitir que los supervisores cambien el estado de una incidencia.
4. El sistema debe permitir que los supervisores asignen o reasignen responsables a una incidencia.
5. El sistema debe registrar un historial de cambios por cada modificación realizada sobre una incidencia.
6. El sistema debe exponer una API REST para consumo del frontend web y de sistemas terceros.

## Requerimientos no funcionales
1. El sistema debe implementar autenticación para identificar a los usuarios que consumen la API.
2. El sistema debe implementar autorización por rol, diferenciando permisos entre operadores, supervisores y sistemas externos.
3. El sistema debe validar los datos de entrada para evitar registros incompletos, inválidos o inconsistentes.
4. El sistema debe soportar picos de hasta 10.000 incidencias por día.
5. La API debe estar documentada y versionada para facilitar el consumo por frontend y terceros.
6. El sistema debe permitir entregas incrementales bajo Scrum con releases quincenales.

## Supuestos
1. Cada incidencia está asociada a una entrega existente en el sistema logístico.
2. Los operadores solo pueden crear y consultar incidencias, pero no asignar responsables ni cerrar incidencias.
3. Los supervisores pueden cambiar estados, asignar responsables y consultar el historial.
4. El portal legado Java cuenta con algún mecanismo de consulta disponible: API, base de datos, servicio o archivo compartido.
5. La autenticación será resuelta mediante JWT, OAuth2 o un proveedor corporativo existente.

## Preguntas abiertas
1. ¿Cuáles son los estados oficiales de una incidencia y sus transiciones permitidas?
2. ¿Qué roles exactos existirán además de operador y supervisor?
3. ¿Qué datos mínimos debe contener una incidencia al momento de ser creada?
4. ¿Qué información debe obtenerse desde el portal legado Java?
5. ¿Cuánto tiempo debe conservarse el historial de auditoría?
6. ¿Los terceros podrán crear incidencias o solo consultar información?


--


# B) Propuesta técnica

## 1. Arquitectura de alto nivel

Se propone una arquitectura basada en API REST con separación por capas, permitiendo que el frontend web y sistemas terceros consuman los mismos servicios de negocio.

```text
Frontend Web
    |
    v
API REST .NET
    |
    +--> Application
    |       |
    |       +--> Casos de uso
    |       +--> DTOs
    |       +--> Validaciones
    |
    +--> Domain
    |       |
    |       +--> Entidades
    |       +--> Reglas de negocio
    |       +--> Enums
    |
    +--> Infrastructure
            |
            +--> Base de datos SQL
            +--> Auditoría
            +--> Integración sistema legado Java
```            

Para el consumo de terceros, la API puede exponerse mediante un API Gateway, permitiendo centralizar autenticación, autorización, rate limiting, versionado y monitoreo.



## 2. Capas / módulos en .NET

**Backend** -> La solución backend se organizaría en una arquitectura por capas:

```text
/backend
  /HelpDesk.Api
  /HelpDesk.Application
  /HelpDesk.Domain
  /HelpDesk.Infrastructure
```

*HelpDesk.API* -> Responsable de exponer los endpoints HTTP.
Incluye: Controllers, middleware de errores, configuración de autenticación/autorización, swagger/OpenAPI, inyección de dependencias.

*HelpDesk.Application* -> Contiene la lógica de aplicación y casos de uso.
Incluye: Services, DTOs, interfaces de repositorios, validadores, manejo de reglas de aplicación.

*HelpDesk.Domain* -> Contiene el núcleo del negocio.
Incluye: Entidades, enums, reglas de dominio, excepciones de negocio.

*HelpDesk.Infrastructure* -> Contiene detalles técnicos externos al dominio.
Incluye: DbContext, Config. EF Core, repositorios, integración con sistema de legado JAVA, logging técnico.

**Frontend** -> El frontend puede implementarse en Angular o React. Para este proyecto se propone Angular, organizado por módulos funcionales.

```text
/frontend
  /src/app
    /core
    /shared
    /features
      /incidents
```

*Core* -> Contiene elementos transversales
Incluye: Interceptos HTTP, manejo de token, guards de rutas, configuración base de API.

*Shared* -> Contiene componentes reutilizables
Incluye: Tabla paginada, modal, spinner, alertas, badges de estado/prioridad.

*Features* -> Contiene la funcionalidad principal
Incluye: Listado de incidencias, filtros, creación de incidencias, detalle de incidencia, cambio de estado, asignación de responasble.



## 3. Estrategia de persistencia y Auditoría

Persistencia -> Se propone utilizar SQL Server como base de datos relacional, ya que el dominio requiere relaciones claras, integridad referencial y consultas estructuradas.
*Tablas principales* -> Incidents, IncidentComments, IncidentHistory, Users

Auditoría -> Cada cambio relevante debe generar un registro en la tabla IncidentHistory.
*Eventos auditables* -> Creación de incidencia, cambio de estado, cambio de prioridad, asignación o resaignación de responsable, cierre.
Ejemplo: 
        IncidentId: 3F8...
        ChangedBy: supervisor@empresa.cl
        FieldName: Status
        OldValue: Open
        NewValue: InProgress
        ChangedAt: 2026-06-15 10:30:00

La auditoría se puede manejar inicialmente dentro de la misma transacción de negocio para asegurar consistencia.
Ejemplo: Actualizar incidencia, guardar historial, confirmar transacción.



## 4. Estrategia de integración con sistema legado (JAVA)

Como el portal legado Java será consultado solo en modo lectura, se propone aislar la integración mediante un servicio adaptador.
HelpDesk.Application
        |
        v
ILegacyIncidentReader
        |
        v
HelpDesk.Infrastructure
        |
        v
JavaLegacyAdapter
        |
        v
Portal legado Java

**Alternativas de integración**

*API REST / SOAP* -> Si el sistema Java expone servicios, se consumirían mediante HttpClient.
Ventajas:
        Menor acoplamiento.
        No se accede directamente a la base de datos.
        Permite controlar contratos.

*Lectura directa a base de datos* -> Si no existe API disponible, se podría consultar una vista o tabla del sistema legado en modo solo lectura.
Ventajas:
        Simple de implementar.
        Útil cuando el sistema legado no expone servicios.
Riesgos:
        Mayor acoplamiento al modelo interno del sistema Java.
        Cambios en tablas podrían afectar la integración.

*Batch programado* -> Si los datos no requieren tiempo real, se podría sincronizar información mediante un proceso batch.
Ventajas:
        Reduce carga sobre el sistema legado.
        Permite controlar horarios y reprocesos.

*Cola de mensajes* -> Si en el futuro el sistema legado publica eventos, se podría integrar mediante mensajería.
Ventajas:
        Bajo acoplamiento.
        Mayor resiliencia.
        Mejor para escenarios asíncronos.

*Propuesta inicial* -> Para este escenario se propone:
    API Gateway + Adapter + consulta solo lectura

La API Gateway centraliza seguridad y consumo externo, mientras que el Adapter encapsula la lógica de integración con el portal Java.



## 5. Manejo de errores y Observabilidad

*Errores*: El backend debe manejar los errores de forma centralizada mediante middleware.
Ejemplos de respuestas:
                        400 Bad Request -> Cuando la request contiene datos inválidos.
                        401 Unauthorized -> Cuando el usuario no está autenticado.
                        403 Forbidden -> Cuando el usuario no tiene permisos.
                        404 Not Found -> Cuando la incidencia no existe.
                        409 Conflict -> Cuando se intenta realizar una transición de estado no permitida.
                        500 Internal Server Error -> Para errores no controlados.

*Observabilidad*: Para asegurar monitoreo y diagnóstico, se propone implementar logs, métricas y trazas.
Logs: Registrar eventos relevantes -> Creación de incidencia, cambio de estado, asignación de responsable, errores de validación.

Métricas: Medir indicadores operativos y técnicos:
    - Cantidad de incidencias creadas por día.
    - Tiempo promedio de respuesta de la API.
    - Cantidad de errores 4xx y 5xx.
    - Cantidad de cambios de estado.

Trazas: Usar trazas distribuidas para seguir una request completa:
    Frontend
    -> API
    -> Base de datos
    -> Sistema legado Java



# C) Decisiones de arquitectura (ADR Mini)

## ADR 001 - Monolito modular vs Microservicios

**Contexto:** El sistema requiere gestionar incidencias, auditoría, usuarios e integración con un legado Java. El alcance inicial es acotado y se trabajará con releases quincenales.  
**Decisión:** Se decide implementar un monolito modular con capas separadas: API, Application, Domain e Infrastructure.  
**Consecuencias:** Se reduce la complejidad inicial de despliegue, monitoreo y comunicación entre servicios. La solución sigue siendo mantenible por la separación de módulos. Si el volumen o el negocio crece, algunos módulos podrían extraerse posteriormente como microservicios.

---

## ADR 002 - EF Core vs Dapper

**Contexto:** El sistema requiere persistir incidencias, usuarios, comentarios, asignaciones e historial de cambios, con relaciones claras e integridad referencial.  
**Decisión:** Se decide usar EF Core como ORM principal para operaciones CRUD y consultas del dominio.  
**Consecuencias:** Se mejora la productividad, mantenibilidad y trazabilidad del modelo de datos mediante entidades y migraciones. Como desventaja, algunas consultas complejas pueden requerir optimización. Si existen reportes pesados o consultas críticas, se podrían implementar con SQL optimizado o Dapper.



# D) Enfoque Ágil

## Sprint 1 (2 semanas)
### Objetivo del Sprint

Entregar una primera versión funcional del módulo de Gestión de Incidencias que permita crear, consultar y gestionar incidencias, incluyendo seguridad básica y auditoría inicial.

---

## User Stories

### 1
**Como** operador  
**Quiero** crear una incidencia cuando una entrega falle  
**Para** registrar el problema y darle seguimiento.

**Estimación:** 5 puntos.

---

### 2
**Como** operador  
**Quiero** consultar el listado de incidencias  
**Para** revisar el estado de los problemas registrados.

**Estimación:** 5 puntos.

---

### 3
**Como** supervisor  
**Quiero** cambiar el estado de una incidencia  
**Para** reflejar su avance durante el proceso de resolución.

**Estimación:** 5 puntos.

---

### 4
**Como** supervisor  
**Quiero** asignar un responsable a una incidencia  
**Para** asegurar que exista una persona encargada de resolverla.

**Estimación:** 3 puntos.

---

### 5
**Como** supervisor  
**Quiero** consultar el historial de cambios de una incidencia  
**Para** conocer las acciones realizadas sobre ella.

**Estimación:** 5 puntos.

---

### 6
**Como** usuario autenticado  
**Quiero** iniciar sesión en el sistema  
**Para** acceder únicamente a las funcionalidades permitidas según mi rol.

**Estimación:** 5 puntos.

---

### 7
**Como** sistema  
**Quiero** registrar eventos de auditoría  
**Para** mantener trazabilidad de las modificaciones realizadas.

**Estimación:** 5 puntos.

---

### 8
**Como** consumidor externo de la API  
**Quiero** consultar incidencias mediante endpoints documentados  
**Para** integrarme con otros sistemas.

**Estimación:** 5 puntos.

---

## Criterios de aceptación

### 1 - Crear incidencia
**Dado** un operador autenticado  
**Cuando** ingresa título, descripción y prioridad válidos  
**Entonces** la incidencia debe registrarse exitosamente.

**Y** debe generarse un identificador único.
**Y** debe quedar en estado "Open".
**Y** debe registrarse la fecha de creación.

---

### 3 - Cambiar estado de incidencia

**Dado** un supervisor autenticado
**Cuando** seleccioan una incidencia existente

**Y** cambia su estado

**Entonces** el nuevo estado debe persistirse correctamente.

**Y** debe registrarse el cambio en la auditoría.
**Y** debe almacenarse el usuario que realizó la modificación.

---

## Estimación total del Sprint

| Historia | Puntos |
|----------|--------|
|     1    |    5   |
|     2    |    5   |
|     3    |    5   |
|     4    |    3   |
|     5    |    5   |
|     6    |    5   |
|     7    |    5   |
|     8    |    5   |

**Total:** 38 Story Points

---

## Riesgos identificados

### Riesgo 1
**Integración con sistema legado Java**
La documentación o acceso al sistema podría ser insuficiente para comprender su estructura e integración.

---

### Riesgo 2
**Cambios de requerimientos**
Las reglas de negocio relacionadas con estados, asignaciones o auditoría podrían modificarse durante el desarrollo.

---

### Riesgo 3
**Problemas de rendimiento**
Las consultas sobre incidencias y auditoría podrían degradarse a medida que aumente el volumen de datos.

---

### Riesgo 4
**Dependencias externas**
Retrasos en la entrega de credenciales, ambientes o accesos necesarios para las integraciones.

---

### Riesgo 5
**Seguridad**
Definiciones tardías sobre autenticación, autorización o gestión de roles podrían afectar el diseño inicial de la API.