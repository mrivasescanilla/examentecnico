using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using HelpDesk.Application.Abstractions;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Exceptions;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Integration;

// Cada test recibe una base nueva: xUnit crea una instancia de la clase por test.
public class ApiTests : IAsyncLifetime
{
    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await _factory.InitializeAsync();
        _client = _factory.CreateAuthenticatedClient();
    }

    public async Task DisposeAsync() => await ((IAsyncLifetime)_factory).DisposeAsync();

    private static readonly object ValidTicket =
        new { title = "Ticket de prueba", description = "Descripción de prueba", priority = "High" };

    private async Task<JsonElement> GetJson(string url) => await _client.GetFromJsonAsync<JsonElement>(url);

    private async Task<string> UpdatedAt(int id) =>
        (await GetJson($"/api/tickets/{id}")).GetProperty("updatedAt").GetString()!;

    private static object Edit(string updatedAt, string title = "Título editado") =>
        new { title, description = "Descripción editada", priority = "Low", status = "Closed", updatedAt };

    private async Task<int[]> ListIds(string query) =>
        (await GetJson($"/api/tickets?{query}")).GetProperty("items").EnumerateArray()
            .Select(t => t.GetProperty("id").GetInt32()).ToArray();

    private static async Task<JsonElement> AssertProblem(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrEmpty(problem.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrEmpty(problem.GetProperty("traceId").GetString()));
        return problem;
    }

    // ---------------------------------------------------------------- Listado

    [Theory]
    [InlineData("", new[] { 6, 5, 4, 3, 2, 1 })]
    [InlineData("status=Open", new[] { 4, 1 })]
    [InlineData("priority=high", new[] { 5, 2 })]
    [InlineData("status=InProgress&priority=Low", new[] { 6 })]
    [InlineData("q=REPORTE", new[] { 6, 2 })]
    [InlineData("q=SESIÓN", new[] { 1 })]
    [InlineData("q=sesion", new[] { 1 })]
    [InlineData("q=CONFIGURACION", new[] { 3 })]
    [InlineData("q=%25", new int[0])]
    [InlineData("q=_", new int[0])]
    [InlineData("page=2&pageSize=4", new[] { 2, 1 })]
    [InlineData("page=9", new int[0])]
    [InlineData("sortBy=priority&sortDir=desc", new[] { 1, 5, 2, 4, 6, 3 })]
    [InlineData("sortBy=status&sortDir=asc", new[] { 1, 4, 2, 6, 3, 5 })]
    [InlineData("sortBy=updatedAt&sortDir=asc", new[] { 1, 2, 3, 4, 6, 5 })]
    [InlineData("sortBy=title&sortDir=asc", new[] { 6, 4, 3, 1, 5, 2 })]
    public async Task Listar_filtra_busca_ordena_y_pagina(string query, int[] expected) =>
        Assert.Equal(expected, await ListIds(query));

    [Fact]
    public async Task Listar_informa_los_totales()
    {
        var page = await GetJson("/api/tickets?pageSize=4");

        Assert.Equal(6, page.GetProperty("totalItems").GetInt32());
        Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
        Assert.Equal(1, page.GetProperty("page").GetInt32());
    }

    [Theory]
    [InlineData("page=0", "page")]
    [InlineData("page=2147483647", "page")]
    [InlineData("page=abc", "page")]
    [InlineData("pageSize=101", "pageSize")]
    [InlineData("status=Nope", "status")]
    [InlineData("status=1", "status")]
    [InlineData("sortBy=password", "sortBy")]
    [InlineData("q=%00zzzzzz", "q")]
    public async Task Listar_con_parametros_invalidos_devuelve_400(string query, string field)
    {
        var problem = await AssertProblem(await _client.GetAsync($"/api/tickets?{query}"), HttpStatusCode.BadRequest);
        Assert.True(problem.GetProperty("errors").TryGetProperty(field, out _), problem.ToString());
    }

    // ---------------------------------------------------------------- Tickets

    [Fact]
    public async Task Crear_devuelve_201_con_Location_y_fechas_UTC()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", ValidTicket);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var saved = await GetJson(response.Headers.Location!.PathAndQuery);
        Assert.Equal("Ticket de prueba", saved.GetProperty("title").GetString());
        Assert.Equal("High", saved.GetProperty("priority").GetString());
        Assert.Equal(ApiFactory.User, saved.GetProperty("createdBy").GetString());
        Assert.EndsWith("Z", saved.GetProperty("createdAt").GetString());
    }

    [Fact]
    public async Task Crear_ignora_los_campos_que_el_cliente_no_controla()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets", new
        {
            id = 999,
            title = "Ticket de prueba",
            description = "Descripción de prueba",
            status = "Closed",
            createdAt = "2000-01-01T00:00:00Z",
            createdBy = "luis.soto@example.com"
        });

        var ticket = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(7, ticket.GetProperty("id").GetInt32());
        Assert.Equal("Open", ticket.GetProperty("status").GetString());
        Assert.Equal(ApiFactory.User, ticket.GetProperty("createdBy").GetString());
        Assert.True(ticket.GetProperty("createdAt").GetDateTime().Year > 2000);
    }

    [Fact]
    public async Task Crear_con_datos_invalidos_informa_cada_campo()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets",
            new { title = "abc", description = "corta", priority = "Urgent" });

        var errors = (await AssertProblem(response, HttpStatusCode.BadRequest)).GetProperty("errors");
        Assert.Equal(["description", "priority", "title"],
            errors.EnumerateObject().Select(e => e.Name).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ esto no es json")]
    [InlineData("""{ "title": 123 }""")]
    [InlineData("""{ "title": "\ud800 título", "description": "Descripción de prueba" }""")]
    public async Task Un_cuerpo_invalido_devuelve_400_sin_detalles_internos(string body)
    {
        var response = await _client.PostAsync("/api/tickets",
            new StringContent(body, Encoding.UTF8, "application/json"));

        var problem = await AssertProblem(response, HttpStatusCode.BadRequest);
        Assert.DoesNotContain("HelpDesk.", problem.ToString());
    }

    [Fact]
    public async Task Escribir_sin_identidad_valida_devuelve_401()
    {
        var anonymous = _factory.CreateClient();
        await AssertProblem(await anonymous.PostAsJsonAsync("/api/tickets", ValidTicket), HttpStatusCode.Unauthorized);

        anonymous.DefaultRequestHeaders.Add("X-User", "nadie@example.com");
        await AssertProblem(await anonymous.PutAsJsonAsync("/api/tickets/1", ValidTicket), HttpStatusCode.Unauthorized);
        await AssertProblem(await anonymous.PatchAsJsonAsync("/api/tickets/1/status", new { status = "Closed" }),
            HttpStatusCode.Unauthorized);
        await AssertProblem(await anonymous.PostAsJsonAsync("/api/tickets/1/comments", new { text = "Hola" }),
            HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task El_email_de_X_User_no_distingue_mayusculas()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User", ApiFactory.User.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/tickets", ValidTicket)).StatusCode);
    }

    [Fact]
    public async Task Editar_cambia_solo_los_campos_editables()
    {
        var response = await _client.PutAsJsonAsync("/api/tickets/2", Edit(await UpdatedAt(2)));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ticket = await GetJson("/api/tickets/2");
        Assert.Equal("Título editado", ticket.GetProperty("title").GetString());
        Assert.Equal("Low", ticket.GetProperty("priority").GetString());
        Assert.Equal("InProgress", ticket.GetProperty("status").GetString());
        Assert.Equal("luis.soto@example.com", ticket.GetProperty("createdBy").GetString());
    }

    [Fact]
    public async Task Editar_un_ticket_cerrado_devuelve_409() =>
        await AssertProblem(await _client.PutAsJsonAsync("/api/tickets/5", Edit(await UpdatedAt(5))), HttpStatusCode.Conflict);

    [Fact]
    public async Task Editar_con_datos_viejos_devuelve_409_y_conserva_el_primer_cambio()
    {
        // Se crea por la API para que la fecha tenga fracciones de segundo, como en el uso real.
        var created = await (await _client.PostAsJsonAsync("/api/tickets", ValidTicket))
            .Content.ReadFromJsonAsync<JsonElement>();
        var url = $"/api/tickets/{created.GetProperty("id").GetInt32()}";
        var read = created.GetProperty("updatedAt").GetString()!;

        var first = await _client.PutAsJsonAsync(url, Edit(read, "Cambio de Ana"));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        await AssertProblem(await _client.PutAsJsonAsync(url, Edit(read, "Cambio de Luis")), HttpStatusCode.Conflict);

        Assert.Equal("Cambio de Ana", (await GetJson(url)).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Editar_sin_updatedAt_devuelve_400()
    {
        var problem = await AssertProblem(
            await _client.PutAsJsonAsync("/api/tickets/1", ValidTicket), HttpStatusCode.BadRequest);
        Assert.True(problem.GetProperty("errors").TryGetProperty("updatedAt", out _), problem.ToString());
    }

    [Fact]
    public async Task Cambiar_estado_valido_200_e_invalido_409()
    {
        var ok = await _client.PatchAsJsonAsync("/api/tickets/1/status", new { status = "InProgress" });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);

        var conflict = await _client.PatchAsJsonAsync("/api/tickets/1/status", new { status = "Closed" });
        await AssertProblem(conflict, HttpStatusCode.Conflict);
        Assert.Equal("InProgress", (await GetJson("/api/tickets/1")).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Un_estado_desconocido_devuelve_400() =>
        await AssertProblem(await _client.PatchAsJsonAsync("/api/tickets/1/status", new { status = "Nope" }),
            HttpStatusCode.BadRequest);

    [Fact]
    public async Task Un_recurso_o_ruta_inexistente_devuelve_404()
    {
        await AssertProblem(await _client.GetAsync("/api/tickets/99"), HttpStatusCode.NotFound);
        await AssertProblem(await _client.PutAsJsonAsync("/api/tickets/99", Edit("2026-12-01T09:00:00Z")),
            HttpStatusCode.NotFound);
        await AssertProblem(await _client.PatchAsJsonAsync("/api/tickets/99/status", new { status = "Closed" }),
            HttpStatusCode.NotFound);
        await AssertProblem(await _client.GetAsync("/api/tickets/99/comments"), HttpStatusCode.NotFound);
        await AssertProblem(await _client.PostAsJsonAsync("/api/tickets/99/comments", new { text = "Hola" }),
            HttpStatusCode.NotFound);
        await AssertProblem(await _client.GetAsync("/api/nada"), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Los_errores_del_framework_usan_el_mismo_formato()
    {
        await AssertProblem(await _client.DeleteAsync("/api/tickets/1"), HttpStatusCode.MethodNotAllowed);
        await AssertProblem(await _client.PostAsync("/api/tickets", new StringContent("x")),
            HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task Los_errores_usan_problem_json_aunque_el_cliente_pida_html()
    {
        _client.DefaultRequestHeaders.Add("Accept", "text/html");

        await AssertProblem(await _client.GetAsync("/api/nada"), HttpStatusCode.NotFound);
        await AssertProblem(await _client.DeleteAsync("/api/tickets/1"), HttpStatusCode.MethodNotAllowed);
    }

    [Fact]
    public async Task Dos_ediciones_simultaneas_producen_un_conflicto()
    {
        using var scope1 = _factory.Services.CreateScope();
        using var scope2 = _factory.Services.CreateScope();
        var first = await scope1.ServiceProvider.GetRequiredService<ITicketRepository>().GetByIdAsync(1, default);
        var second = await scope2.ServiceProvider.GetRequiredService<ITicketRepository>().GetByIdAsync(1, default);

        first!.ChangeStatus(TicketStatus.InProgress, DateTime.UtcNow);
        await scope1.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(default);

        second!.ChangeStatus(TicketStatus.Closed, DateTime.UtcNow.AddSeconds(1));
        await Assert.ThrowsAsync<ConflictException>(() =>
            scope2.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(default));
    }

    // ---------------------------------------------------------------- Comentarios

    [Fact]
    public async Task Comentar_agrega_al_final_y_conserva_el_texto()
    {
        const string text = "<b>Ñandú</b> 😀";
        var response = await _client.PostAsJsonAsync("/api/tickets/1/comments", new { text });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var comments = (await GetJson("/api/tickets/1/comments")).EnumerateArray().ToArray();
        Assert.Equal(3, comments.Length);
        Assert.Equal(text, comments[^1].GetProperty("text").GetString());
        Assert.Equal(ApiFactory.User, comments[^1].GetProperty("createdBy").GetString());
    }

    [Fact]
    public async Task Un_comentario_invalido_devuelve_400() =>
        await AssertProblem(await _client.PostAsJsonAsync("/api/tickets/1/comments", new { text = " a " }),
            HttpStatusCode.BadRequest);

    // ---------------------------------------------------------------- Error inesperado

    [Fact]
    public async Task Un_error_inesperado_devuelve_500_sin_filtrar_detalles()
    {
        using var broken = _factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddScoped<ICommentRepository, BrokenComments>()));

        var problem = await AssertProblem(
            await broken.CreateClient().GetAsync("/api/tickets/1/comments"), HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("secreto", problem.ToString());
    }

    private class BrokenComments : ICommentRepository
    {
        public Task<IReadOnlyList<Comment>> GetByTicketAsync(int ticketId, CancellationToken ct) =>
            throw new InvalidOperationException("detalle secreto");

        public void Add(Comment comment) => throw new InvalidOperationException("detalle secreto");
    }
}
