using HelpDesk.Domain.Enums;

namespace HelpDesk.Domain.Rules;

public static class TicketStatusTransitions
{
    public static bool IsAllowed(TicketStatus from, TicketStatus to) => (from, to) switch
    {
        (TicketStatus.Open, TicketStatus.InProgress) => true,
        (TicketStatus.Open, TicketStatus.Closed) => true,
        (TicketStatus.InProgress, TicketStatus.Open) => true,
        (TicketStatus.InProgress, TicketStatus.Resolved) => true,
        (TicketStatus.Resolved, TicketStatus.InProgress) => true,
        (TicketStatus.Resolved, TicketStatus.Closed) => true,
        _ => false
    };
}
