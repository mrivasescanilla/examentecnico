namespace HelpDesk.Domain.Entities;

public class Comment
{
    private Comment() { }

    public Comment(int ticketId, string text, User createdBy, DateTime utcNow)
    {
        TicketId = ticketId;
        Text = text;
        CreatedBy = createdBy;
        CreatedById = createdBy.Id;
        CreatedAt = utcNow;
    }

    public int Id { get; private set; }
    public int TicketId { get; private set; }
    public string Text { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public int CreatedById { get; private set; }
    public User CreatedBy { get; private set; } = null!;
}
