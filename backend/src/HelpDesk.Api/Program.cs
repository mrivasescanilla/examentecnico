using System.Text.Json.Serialization;
using HelpDesk.Api.Middleware;
using HelpDesk.Api.Security;
using HelpDesk.Api.Swagger;
using HelpDesk.Application;
using HelpDesk.Application.Abstractions;
using HelpDesk.Infrastructure;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(config => config.ReadFrom.Configuration(builder.Configuration));

var connectionString = builder.Configuration.GetConnectionString("HelpDesk")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'HelpDesk'.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HeaderCurrentUser>();

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context => Problems.Complete(context.HttpContext, context.ProblemDetails));
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = Problems.FromModelState)
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HelpDesk API",
        Version = "v1",
        Description = "Administración de tickets de soporte."
    });
    options.AddSecurityDefinition(HeaderCurrentUser.HeaderName, new OpenApiSecurityScheme
    {
        Name = HeaderCurrentUser.HeaderName,
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "Email de un usuario registrado, por ejemplo ana.perez@example.com."
    });
    options.OperationFilter<UserHeaderOperationFilter>();
    foreach (var file in Directory.EnumerateFiles(AppContext.BaseDirectory, "HelpDesk.*.xml"))
        options.IncludeXmlComments(file);
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
// Da el mismo formato de error a rutas inexistentes (404) y métodos no permitidos (405).
app.UseStatusCodePages(pages =>
{
    var status = pages.HttpContext.Response.StatusCode;
    return Problems.WriteAsync(pages.HttpContext,
        Problems.Create(pages.HttpContext, status, ReasonPhrases.GetReasonPhrase(status)));
});

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        await db.Database.MigrateAsync();
        await SampleDataSeeder.SeedAsync(db);
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

await app.RunAsync();

// Visible para WebApplicationFactory en los tests de integración.
public partial class Program;
