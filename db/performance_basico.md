# Indices Propuestos:

CREATE INDEX IX_Tickets_Status_Priority_CreatedAt
ON Tickets (Status, Priority, CreatedAt DESC);

**Por qué: mejora el listado paginado de tickets filtrando por Status y Priority, y ordenando por CreatedAt**

CREATE INDEX IX_Comments_TicketId
ON Comments (TicketId);

**Por qué: mejora el conteo de comentarios por ticket y los JOIN entre Tickets y Comments.**


# Validación de mejoras:

*Validaría comparando antes y después de crear los índices usando:*

SET STATISTICS IO ON;
SET STATISTICS TIME ON;

*Luego ejecutaría las consultas principales y revisaría:*

- Menos lecturas lógicas
- Menor tiempo de CPU
- Menor tiempo total de ejecución

*También revisaría el Actual Execution Plan en SQL Server Management Studio para verificar si la consulta usa:*

- Index Seek en vez de Table Scan
- Menor costo estimado
- Menos operaciones costosas como Sort o Hash Match


# Antipatrones
1. Un antipatrón sería usar funciones sobre columnas filtradas: 
    WHERE LOWER(Title) LIKE '%' + LOWER(@Q) + '%'
**Por qué: Esto puede impedir que SQL Server aproveche bien un índice sobre Title.**

2. Uso excesivo de comodines al inicio del LIKE:
    WHERE Title LIKE '%error%'
**Por qué: Aunque exista un índice en Title, SQL Server normalmente no puede usarlo eficientemente porque desconoce el inicio del texto**
            **provoca Index Scan o Table Scan**

3. Otro antipatrón importante sería no indexar claves foráneas como:
    Comments.TicketId
**Por qué: afecta directamente los JOIN, COUNT de comentarios más costos y búsquedas de comentarios por ticket, mayor cantidad de lecturas**

4. Uso de SELECT *: 
    SELECT *
    FROM Tickets;
**Por qué: Recupera columnas innecesarias, aumenta consumo de memoria y red, puede impedir el uso de índices cubrientes (Covering Index)**  

5. Falta de paginación:
    SELECT Id, Title
    FROM Tickets
    ORDER BY CreatedAt DESC;
**Por qué: Si existen miles de registros: Se envían todos al cliente, mayor consumo de memoria, mayor tráfico de red.**
*Corrección: OFFSET ... FETCH ...*    