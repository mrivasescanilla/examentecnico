using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistence;

/// <summary>Carga los datos de ejemplo de Examen.sql si la base está vacía.</summary>
public static class SampleDataSeeder
{
    public static async Task SeedAsync(HelpDeskDbContext db, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(ct))
            return;

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var ana = new User("ana.perez@example.com", "Ana Pérez");
        var luis = new User("luis.soto@example.com", "Luis Soto");
        var carla = new User("carla.munoz@example.com", "Carla Muñoz");

        Ticket[] tickets =
        [
            NewTicket("Error al iniciar sesión",
                "El sistema muestra un error 500 al ingresar con credenciales válidas.",
                TicketPriority.Critical, ana, At(1, 9, 0), At(1, 9, 0)),
            NewTicket("Reporte mensual muy lento",
                "La generación del reporte mensual tarda más de cinco minutos.",
                TicketPriority.High, luis, At(2, 10, 30), At(3, 15, 0),
                TicketStatus.InProgress),
            NewTicket("Corregir texto en el menú",
                "La opción Configuración aparece mal escrita en el menú principal.",
                TicketPriority.Low, carla, At(3, 11, 15), At(4, 12, 0),
                TicketStatus.InProgress, TicketStatus.Resolved),
            NewTicket("Agregar filtro por fecha",
                "Se necesita filtrar el listado de tickets por rango de fechas.",
                TicketPriority.Medium, ana, At(4, 14, 45), At(4, 14, 45)),
            NewTicket("No llegan las notificaciones",
                "Los usuarios no reciben correos cuando cambia el estado del ticket.",
                TicketPriority.High, luis, At(5, 8, 20), At(9, 17, 30),
                TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed),
            NewTicket("Actualizar logo corporativo",
                "Reemplazar el logo antiguo en la cabecera y en los reportes.",
                TicketPriority.Low, carla, At(7, 16, 0), At(8, 9, 10),
                TicketStatus.InProgress)
        ];

        // Se guardan de a uno para que los Id coincidan con los de Examen.sql.
        await AddInOrderAsync(db, [ana, luis, carla], ct);
        await AddInOrderAsync(db, tickets, ct);
        await AddInOrderAsync(db,
        [
            new Comment(tickets[0].Id, "Ocurre con todos los navegadores.", ana, At(1, 9, 30)),
            new Comment(tickets[0].Id, "Revisando los registros del servidor.", luis, At(1, 10, 0)),
            new Comment(tickets[1].Id, "Falta un índice en la consulta principal.", carla, At(3, 15, 0)),
            new Comment(tickets[2].Id, "Texto corregido y publicado.", luis, At(4, 12, 0)),
            new Comment(tickets[3].Id, "Debería incluir también un filtro por estado.", carla, At(4, 16, 0)),
            new Comment(tickets[4].Id, "El servidor de correo tenía la clave vencida.", ana, At(8, 11, 0)),
            new Comment(tickets[4].Id, "Confirmado, los correos ya están llegando.", luis, At(9, 17, 30)),
            new Comment(tickets[5].Id, "Logo nuevo aplicado en la cabecera.", carla, At(8, 9, 10))
        ], ct);

        await transaction.CommitAsync(ct);
    }

    private static DateTime At(int day, int hour, int minute) =>
        new(2026, 12, day, hour, minute, 0, DateTimeKind.Utc);

    private static Ticket NewTicket(string title, string description, TicketPriority priority, User user,
        DateTime createdAt, DateTime updatedAt, params TicketStatus[] statuses)
    {
        var ticket = new Ticket(title, description, priority, user, createdAt);
        foreach (var status in statuses)
            ticket.ChangeStatus(status, updatedAt);
        return ticket;
    }

    private static async Task AddInOrderAsync(HelpDeskDbContext db, object[] entities, CancellationToken ct)
    {
        foreach (var entity in entities)
        {
            db.Add(entity);
            await db.SaveChangesAsync(ct);
        }
    }
}
