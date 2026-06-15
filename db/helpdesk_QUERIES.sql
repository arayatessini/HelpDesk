-- 1. Listado paginado** de tickets por `Status` y `Priority`, incluyendo:
--    - total de comentarios por ticket
--    - nombre del creador

DECLARE @Status INT = 0;
DECLARE @Priority INT = 2;
DECLARE @Page INT = 1;
DECLARE @PageSize INT = 10;

SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    t.UpdatedAt,
    u.DisplayName AS CreatedByName,
    COUNT(c.Id) AS TotalComments
FROM Tickets t
INNER JOIN Users u ON u.Id = t.CreatedBy
LEFT JOIN Comments c ON c.TicketId = t.Id
WHERE t.Status = @Status
AND t.Priority = @Priority
GROUP BY
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    t.UpdatedAt,
    u.DisplayName
ORDER BY t.CreatedAt DESC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;


-- 2. Top 5 usuarios que más tickets crearon en el último mes

SELECT TOP 5
    u.Id,
    u.DisplayName,
    u.Email,
    COUNT(t.Id) AS TotalTickets
FROM Users u
INNER JOIN Tickets t  ON t.CreatedBy = u.Id
WHERE t.CreatedAt >= DATEADD(MONTH, -1, GETUTCDATE())
GROUP BY
    u.Id,
    u.DisplayName,
    u.Email
ORDER BY TotalTickets DESC;


-- 3. Buscar tickets donde `q` aparezca en Title o Description (case-insensitive si aplica)

DECLARE @Q NVARCHAR(100) = 'error';

SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    u.DisplayName AS CreatedByName,
    COUNT(c.Id) AS TotalComments
FROM Tickets t
INNER JOIN Users u ON u.Id = t.CreatedBy
LEFT JOIN Comments c ON c.TicketId = t.Id
WHERE LOWER(t.Title) LIKE '%' + LOWER(@Q) + '%'
   OR LOWER(t.Description) LIKE '%' + LOWER(@Q) + '%'
GROUP BY
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    u.DisplayName
ORDER BY t.CreatedAt DESC;



-- 4. Tickets “atrasados”: creados hace más de X días y NO cerrados

DECLARE @Days INT = 7;

SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    u.DisplayName AS CreatedByName,
    COUNT(c.Id) AS TotalComments
FROM Tickets t
INNER JOIN Users u ON u.Id = t.CreatedBy
LEFT JOIN Comments c ON c.TicketId = t.Id
WHERE t.CreatedAt < DATEADD(DAY, -@Days, GETUTCDATE())
  AND t.Status <> 3
GROUP BY
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.CreatedAt,
    u.DisplayName
ORDER BY t.CreatedAt ASC;