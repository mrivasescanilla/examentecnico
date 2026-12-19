using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;
using HelpDesk.Domain.Rules;

namespace HelpDesk.Tests.Unit;

public class TicketTests
{
    private static readonly DateTime Created = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Later = Created.AddHours(1);

    private static readonly HashSet<(TicketStatus, TicketStatus)> Allowed =
    [
        (TicketStatus.Open, TicketStatus.InProgress),
        (TicketStatus.Open, TicketStatus.Closed),
        (TicketStatus.InProgress, TicketStatus.Open),
        (TicketStatus.InProgress, TicketStatus.Resolved),
        (TicketStatus.Resolved, TicketStatus.InProgress),
        (TicketStatus.Resolved, TicketStatus.Closed)
    ];

    public static TheoryData<TicketStatus, TicketStatus> AllPairs()
    {
        var data = new TheoryData<TicketStatus, TicketStatus>();
        foreach (var from in Enum.GetValues<TicketStatus>())
            foreach (var to in Enum.GetValues<TicketStatus>())
                data.Add(from, to);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public void Solo_se_permiten_las_transiciones_definidas(TicketStatus from, TicketStatus to) =>
        Assert.Equal(Allowed.Contains((from, to)), TicketStatusTransitions.IsAllowed(from, to));

    [Fact]
    public void Un_ticket_nuevo_queda_abierto()
    {
        var ticket = NewTicket();

        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(Created, ticket.UpdatedAt);
    }

    [Fact]
    public void Cambiar_el_estado_actualiza_UpdatedAt_y_conserva_CreatedAt()
    {
        var ticket = NewTicket();

        ticket.ChangeStatus(TicketStatus.InProgress, Later);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(Later, ticket.UpdatedAt);
        Assert.Equal(Created, ticket.CreatedAt);
    }

    [Fact]
    public void Una_transicion_invalida_no_modifica_el_ticket()
    {
        var ticket = NewTicket();

        Assert.Throws<ConflictException>(() => ticket.ChangeStatus(TicketStatus.Resolved, Later));

        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(Created, ticket.UpdatedAt);
    }

    [Fact]
    public void Un_ticket_cerrado_no_se_puede_editar()
    {
        var ticket = NewTicket();
        ticket.ChangeStatus(TicketStatus.Closed, Later);

        Assert.Throws<ConflictException>(
            () => ticket.Update("Otro título", "Otra descripción", TicketPriority.High, Later));
        Assert.Equal("Título", ticket.Title);
    }

    private static Ticket NewTicket() =>
        new("Título", "Descripción larga", TicketPriority.Low, new User("a@example.com", "Ana"), Created);
}
