#Performance básico


En `Examen.sql` ya se crearon estos tres índices: 
-IX_Ticket_Status
-IX_Ticket_CreatedBy  
-IX_Comment_TicketId

Por tanto se propondrá dos indices aparte de estos.

**Índice 1: `Ticket (CreatedBy, CreatedAt)`, para el Top 5 de usuarios (consulta 2)

```sql
CREATE INDEX IX_Ticket_CreatedBy_CreatedAt ON Ticket (CreatedBy, CreatedAt);
DROP INDEX IX_Ticket_CreatedBy;  -- queda cubierto por el nuevo
```
**Argumento
Con el índice actual sobre `CreatedBy`, SQLite encuentra los tickets de cada usuario, pero tiene que leer cada fila para revisar si `CreatedAt` está en el último mes. 
Con `CreatedAt` dentro del índice, salta directo al rango de fechas y puede hacer el conteo sin tocar la tabla. 


**Índice 2: `Ticket (Status, Priority, CreatedAt)`, para el listado paginado (consulta 1)

```sql
CREATE INDEX IX_Ticket_Status_Priority_CreatedAt ON Ticket (Status, Priority, CreatedAt);
DROP INDEX IX_Ticket_Status;  -- queda cubierto por el nuevo
```

**Argumento 
La consulta filtra estado y prioridad y ordena por fecha. Con este índice, los tickets que cumplen el filtro ya vienen ordenados por tanto maximizamos el Performance de la consulta.
El índice también sirve al listado de la API, que filtra y ordena igual.


**Cómo validar la mejora

1. En primer lugar insertar un volumen más grande de datos a la bd mediente datos de pruebas. unos cientos de miles estaría bien.
2. Luego ejecutar `ANALYZE` después de crear los índices lo que queda guardado en `sqlite_stat1`. 
   Esto nos indica que cuántas filas hay y qué tan selectivo es cada índice, entre menos filas tiene el segundo número con relación al primero significa que el filtro es más selectivo.   
3. En DB Browser o en cuaquier editor puedo ver el tiempo de ejecución en milisegundos donde puedo ir comparando los tiempos antes y después de aplicar un indice.


**Antipatrón

1. Faltaría un índice en una clave foránea `Comment.CreatedBy`, pero como ninguna consulta filtra por esa columna, quizás no se justificaría.
2. Se usó la función replace en la consulta3 del ejercicio, esto para que la query filtre por acentos o sin acentos, se podría ver como optimizar eso.