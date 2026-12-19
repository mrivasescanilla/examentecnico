using FluentValidation;
using HelpDesk.Application.Comments;
using HelpDesk.Application.Common;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace HelpDesk.Tests.Unit;

public class ServiceTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly User Ana = new("ana@example.com", "Ana");

    private readonly FakeTickets _tickets = new();
    private readonly FakeComments _comments = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new() { Email = Ana.Email };
    private readonly TicketService _ticketService;
    private readonly CommentService _commentService;

    public ServiceTests()
    {
        var currentUser = new CurrentUserService(_currentUser, new FakeUsers(Ana));
        var clock = new FixedClock(Now);
        _ticketService = new TicketService(_tickets, _unitOfWork, currentUser, new TicketListValidator(),
            new CreateTicketValidator(), new UpdateTicketValidator(), new ChangeTicketStatusValidator(),
            clock, NullLogger<TicketService>.Instance);
        _commentService = new CommentService(_tickets, _comments, _unitOfWork, currentUser,
            new CreateCommentValidator(), clock, NullLogger<CommentService>.Instance);
        _tickets.Stored[1] = new Ticket("Original", "Descripción original", TicketPriority.Low, Ana, Now.AddDays(-1));
    }

    [Fact]
    public async Task Crear_recorta_espacios_y_aplica_valores_por_defecto()
    {
        var result = await _ticketService.CreateAsync(
            new CreateTicketRequest { Title = "  Nuevo ticket  ", Description = "  Una descripción  " }, default);

        var ticket = Assert.Single(_tickets.Added);
        Assert.Equal("Nuevo ticket", ticket.Title);
        Assert.Equal("Una descripción", ticket.Description);
        Assert.Equal(TicketPriority.Medium, result.Priority);
        Assert.Equal(TicketStatus.Open, result.Status);
        Assert.Equal(Now, result.CreatedAt);
        Assert.Equal(Ana.Email, result.CreatedBy);
        Assert.Equal(1, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Los_espacios_no_cuentan_para_el_largo_minimo()
    {
        var request = new CreateTicketRequest { Title = "  ab   ", Description = "Una descripción" };

        await Assert.ThrowsAsync<ValidationException>(() => _ticketService.CreateAsync(request, default));
        Assert.Equal(0, _unitOfWork.Saves);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nadie@example.com")]
    public async Task Escribir_sin_un_usuario_valido_falla(string? email)
    {
        _currentUser.Email = email;

        await Assert.ThrowsAsync<UnauthenticatedException>(() => _ticketService.CreateAsync(
            new CreateTicketRequest { Title = "Nuevo ticket", Description = "Una descripción" }, default));
        await Assert.ThrowsAsync<UnauthenticatedException>(() => _commentService.CreateAsync(
            1, new CreateCommentRequest { Text = "Hola" }, default));
        Assert.Equal(0, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Editar_cambia_los_campos_y_UpdatedAt()
    {
        var result = await _ticketService.UpdateAsync(1,
            new UpdateTicketRequest
            {
                Title = "Editado", Description = "Descripción nueva", Priority = "high", UpdatedAt = Now.AddDays(-1)
            }, default);

        Assert.Equal("Editado", result.Title);
        Assert.Equal(TicketPriority.High, result.Priority);
        Assert.Equal(Now, result.UpdatedAt);
        Assert.Equal(Now.AddDays(-1), result.CreatedAt);
    }

    [Fact]
    public async Task Una_transicion_invalida_no_se_guarda()
    {
        await Assert.ThrowsAsync<ConflictException>(() =>
            _ticketService.ChangeStatusAsync(1, new ChangeTicketStatusRequest { Status = "Resolved" }, default));
        Assert.Equal(0, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Un_ticket_inexistente_lanza_NotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _ticketService.GetByIdAsync(99, default));
        await Assert.ThrowsAsync<NotFoundException>(() => _commentService.GetByTicketAsync(99, default));
        await Assert.ThrowsAsync<NotFoundException>(() => _commentService.CreateAsync(
            99, new CreateCommentRequest { Text = "Hola" }, default));
        Assert.Empty(_comments.Added);
    }

    [Fact]
    public async Task El_listado_usa_orden_por_defecto_y_calcula_las_paginas()
    {
        var page = await _ticketService.SearchAsync(new TicketListRequest { Q = "   " }, default);

        Assert.Equal(new TicketSearchCriteria(null, null, null, 1, 20, TicketSortField.CreatedAt, SortDirection.Desc),
            _tickets.LastCriteria);
        Assert.Equal(3, page.TotalPages);
    }

    [Fact]
    public async Task Comentar_guarda_autor_y_fecha()
    {
        var result = await _commentService.CreateAsync(1, new CreateCommentRequest { Text = " Hola " }, default);

        Assert.Equal("Hola", result.Text);
        Assert.Equal(Ana.Email, result.CreatedBy);
        Assert.Equal(Now, result.CreatedAt);
        Assert.Equal(1, _unitOfWork.Saves);
    }
}
