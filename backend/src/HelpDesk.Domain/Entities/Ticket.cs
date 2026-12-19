using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;
using HelpDesk.Domain.Rules;

namespace HelpDesk.Domain.Entities;

public class Ticket
{
    private Ticket() { }

    public Ticket(string title, string description, TicketPriority priority, User createdBy, DateTime utcNow)
    {
        Title = title;
        Description = description;
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedBy = createdBy;
        CreatedById = createdBy.Id;
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public int CreatedById { get; private set; }
    public User CreatedBy { get; private set; } = null!;

    public void Update(string title, string description, TicketPriority priority, DateTime utcNow)
    {
        if (Status == TicketStatus.Closed)
            throw new ConflictException("No se puede editar un ticket cerrado.");

        Title = title;
        Description = description;
        Priority = priority;
        UpdatedAt = utcNow;
    }

    public void ChangeStatus(TicketStatus newStatus, DateTime utcNow)
    {
        if (!TicketStatusTransitions.IsAllowed(Status, newStatus))
            throw new ConflictException($"No se puede cambiar el estado de {Status} a {newStatus}.");

        Status = newStatus;
        UpdatedAt = utcNow;
    }
}
