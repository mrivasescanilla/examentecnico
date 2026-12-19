-- Base de datos: Examen (SQLite)
-- Debe activarse en cada conexión para que se validen las claves foráneas.
PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------------
-- Tablas
-- ---------------------------------------------------------------------------

CREATE TABLE "User" (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Email       TEXT NOT NULL COLLATE NOCASE UNIQUE
                CHECK (length(Email) BETWEEN 1 AND 256),
    DisplayName TEXT NOT NULL
                CHECK (length(DisplayName) BETWEEN 2 AND 100)
);

CREATE TABLE Ticket (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Title       TEXT NOT NULL
                CHECK (length(Title) BETWEEN 5 AND 120),
    Description TEXT NOT NULL
                CHECK (length(Description) BETWEEN 10 AND 2000),
    Priority    TEXT NOT NULL DEFAULT 'Medium'
                CHECK (Priority IN ('Low', 'Medium', 'High', 'Critical')),
    Status      TEXT NOT NULL DEFAULT 'Open'
                CHECK (Status IN ('Open', 'InProgress', 'Resolved', 'Closed')),
    CreatedAt   TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,  -- UTC
    UpdatedAt   TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,  -- UTC, lo actualiza la aplicación
    CreatedBy   INTEGER NOT NULL,
    FOREIGN KEY (CreatedBy) REFERENCES "User" (Id)
);

CREATE TABLE Comment (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketId  INTEGER NOT NULL,
    Text      TEXT NOT NULL
              CHECK (length(Text) BETWEEN 2 AND 1000),
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,  -- UTC
    CreatedBy INTEGER NOT NULL,
    FOREIGN KEY (TicketId)  REFERENCES Ticket (Id) ON DELETE CASCADE,
    FOREIGN KEY (CreatedBy) REFERENCES "User" (Id)
);

CREATE INDEX IX_Ticket_Status    ON Ticket (Status);
CREATE INDEX IX_Ticket_CreatedBy ON Ticket (CreatedBy);
CREATE INDEX IX_Comment_TicketId ON Comment (TicketId);

-- ---------------------------------------------------------------------------
-- Datos de ejemplo
-- ---------------------------------------------------------------------------

INSERT INTO "User" (Id, Email, DisplayName) VALUES
    (1, 'ana.perez@example.com',   'Ana Pérez'),
    (2, 'luis.soto@example.com',   'Luis Soto'),
    (3, 'carla.munoz@example.com', 'Carla Muñoz');

INSERT INTO Ticket (Id, Title, Description, Priority, Status, CreatedAt, UpdatedAt, CreatedBy) VALUES
    (1, 'Error al iniciar sesión',       'El sistema muestra un error 500 al ingresar con credenciales válidas.', 'Critical', 'Open',       '2026-17-01 09:00:00', '2026-17-01 09:00:00', 1),
    (2, 'Reporte mensual muy lento',     'La generación del reporte mensual tarda más de cinco minutos.',         'High',     'InProgress', '2026-17-02 10:30:00', '2026-17-03 15:00:00', 2),
    (3, 'Corregir texto en el menú',     'La opción Configuración aparece mal escrita en el menú principal.',     'Low',      'Resolved',   '2026-17-03 11:15:00', '2026-17-04 12:00:00', 3),
    (4, 'Agregar filtro por fecha',      'Se necesita filtrar el listado de tickets por rango de fechas.',        'Medium',   'Open',       '2026-17-04 14:45:00', '2026-17-04 14:45:00', 1),
    (5, 'No llegan las notificaciones',  'Los usuarios no reciben correos cuando cambia el estado del ticket.',   'High',     'Closed',     '2026-17-05 08:20:00', '2026-17-09 17:30:00', 2),
    (6, 'Actualizar logo corporativo',   'Reemplazar el logo antiguo en la cabecera y en los reportes.',          'Low',      'InProgress', '2026-17-07 16:00:00', '2026-17-08 09:10:00', 3);

INSERT INTO Comment (Id, TicketId, Text, CreatedAt, CreatedBy) VALUES
    (1, 1, 'Ocurre con todos los navegadores.',                '2026-17-01 09:30:00', 1),
    (2, 1, 'Revisando los registros del servidor.',            '2026-17-01 10:00:00', 2),
    (3, 2, 'Falta un índice en la consulta principal.',        '2026-17-03 15:00:00', 3),
    (4, 3, 'Texto corregido y publicado.',                     '2026-17-04 12:00:00', 2),
    (5, 4, 'Debería incluir también un filtro por estado.',    '2026-17-04 16:00:00', 3),
    (6, 5, 'El servidor de correo tenía la clave vencida.',    '2026-17-08 11:00:00', 1),
    (7, 5, 'Confirmado, los correos ya están llegando.',       '2026-17-09 17:30:00', 2),
    (8, 6, 'Logo nuevo aplicado en la cabecera.',              '2026-17-08 09:10:00', 3);

COMMIT;
