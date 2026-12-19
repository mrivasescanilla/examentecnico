-- Parte B: consultas sobre la base Examen (SQLite)

-- 1. Listado paginado por Status y Priority,

SELECT 
	 t.Id, 
	 t.Title, 
	 t.Priority, 
	 t.Status, 
	 t.CreatedAt,
     u.DisplayName AS Creador, 
	 COUNT(c.Id) AS TotalComentarios
FROM (SELECT Id, Title, Priority, Status, CreatedAt, CreatedBy
      FROM Ticket
      WHERE Status = 'Open' --Filtro de ejemplo se puede cambiar
	  AND Priority = 'High' --Filtro de ejemplo se puede cambiar
      ORDER BY CreatedAt DESC, Id DESC
      LIMIT 10 OFFSET 0) t --Se pone limite 10 porque se pidió paginación y offset numero de página
JOIN User u          ON u.Id = t.CreatedBy
LEFT JOIN Comment c  ON c.TicketId = t.Id
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt DESC, t.Id DESC;



-- 2. Top 5 usuarios que más tickets crearon en el último mes

SELECT
    u.Id,
    u.DisplayName       AS Usuario,
    u.Email,
    COUNT(t.Id)         AS TicketsCreados
FROM User u
JOIN Ticket t ON t.CreatedBy = u.Id
WHERE t.CreatedAt >= datetime('now', '-1 month')
GROUP BY u.Id, u.DisplayName, u.Email
ORDER BY TicketsCreados DESC, u.DisplayName
LIMIT 5;


-- 3. Tickets donde q aparece en Title o Description, sin distinguir mayúsculas ni acentos


SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    u.DisplayName       AS Creador,
    COUNT(c.Id)         AS TotalComentarios
FROM Ticket t
JOIN "User" u        ON u.Id = t.CreatedBy
LEFT JOIN Comment c  ON c.TicketId = t.Id
WHERE instr(
        lower(replace(replace(replace(replace(replace(replace(replace(
              replace(replace(replace(replace(replace(replace(replace(
              t.Title || char(1) || t.Description,
              'á','a'),'é','e'),'í','i'),'ó','o'),'ú','u'),'ü','u'),'ñ','n'),
              'Á','a'),'É','e'),'Í','i'),'Ó','o'),'Ú','u'),'Ü','u'),'Ñ','n')),
        'sesion') > 0 --Filtro de ejemplo se puede cambiar
GROUP BY t.Id, t.Title, t.Description, t.Status, u.DisplayName
ORDER BY t.CreatedAt DESC, t.Id DESC
LIMIT 10 OFFSET 0;



-- 4. Tickets atrasados: creados hace más de X días y no cerrados


SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    CAST(julianday('now') - julianday(t.CreatedAt) AS INTEGER) AS DiasAbierto,
    u.DisplayName       AS Creador,
    COUNT(c.Id)         AS TotalComentarios
FROM Ticket t
JOIN "User" u        ON u.Id = t.CreatedBy
LEFT JOIN Comment c  ON c.TicketId = t.Id
WHERE t.Status <> 'Closed'
  AND t.CreatedAt < datetime('now', '-7 days')  --en este caso son 7 días
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt, t.Id
LIMIT 10 OFFSET 0;
