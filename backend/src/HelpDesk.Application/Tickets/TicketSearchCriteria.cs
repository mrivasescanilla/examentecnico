using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Tickets;

public enum TicketSortField
{
    CreatedAt,
    UpdatedAt,
    Priority,
    Status,
    Title
}

public enum SortDirection
{
    Asc,
    Desc
}

public record TicketSearchCriteria(
    TicketStatus? Status,
    TicketPriority? Priority,
    string? Text,
    int Page,
    int PageSize,
    TicketSortField SortBy,
    SortDirection SortDir);
