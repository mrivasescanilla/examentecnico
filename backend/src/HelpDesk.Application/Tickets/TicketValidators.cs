using FluentValidation;
using HelpDesk.Application.Common;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Tickets;

public class CreateTicketValidator : AbstractValidator<CreateTicketRequest>
{
    public CreateTicketValidator()
    {
        RuleFor(x => x.Title).TicketTitle();
        RuleFor(x => x.Description).TicketDescription();
        RuleFor(x => x.Priority).EnumName<CreateTicketRequest, TicketPriority>();
    }
}

public class UpdateTicketValidator : AbstractValidator<UpdateTicketRequest>
{
    public UpdateTicketValidator()
    {
        RuleFor(x => x.Title).TicketTitle();
        RuleFor(x => x.Description).TicketDescription();
        RuleFor(x => x.Priority).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Es obligatorio.")
            .EnumName<UpdateTicketRequest, TicketPriority>();
        RuleFor(x => x.UpdatedAt).NotNull().WithMessage("Es obligatorio.");
    }
}

public class ChangeTicketStatusValidator : AbstractValidator<ChangeTicketStatusRequest>
{
    public ChangeTicketStatusValidator()
    {
        RuleFor(x => x.Status).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Es obligatorio.")
            .EnumName<ChangeTicketStatusRequest, TicketStatus>();
    }
}

public class TicketListValidator : AbstractValidator<TicketListRequest>
{
    // El tope de página evita que (page - 1) * pageSize desborde un int.
    public const int MaxPage = 1_000_000;
    public const int MaxPageSize = 100;
    public const int MaxQueryLength = 200;

    public TicketListValidator()
    {
        RuleFor(x => x.Page).InclusiveBetween(1, MaxPage)
            .WithMessage($"Debe estar entre 1 y {MaxPage}.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize)
            .WithMessage($"Debe estar entre 1 y {MaxPageSize}.");
        RuleFor(x => x.Q).MaximumLength(MaxQueryLength)
            .WithMessage($"Debe tener como máximo {MaxQueryLength} caracteres.");
        // SQLite corta el patrón en un carácter nulo: "\0abc" devolvería todos los tickets.
        RuleFor(x => x.Q).NoControlCharacters();
        RuleFor(x => x.Status).EnumName<TicketListRequest, TicketStatus>();
        RuleFor(x => x.Priority).EnumName<TicketListRequest, TicketPriority>();
        RuleFor(x => x.SortBy).EnumName<TicketListRequest, TicketSortField>();
        RuleFor(x => x.SortDir).EnumName<TicketListRequest, SortDirection>();
    }
}
