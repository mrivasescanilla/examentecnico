using FluentValidation;
using HelpDesk.Application.Comments;
using HelpDesk.Application.Common;
using HelpDesk.Application.Tickets;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IValidator<TicketListRequest>, TicketListValidator>();
        services.AddSingleton<IValidator<CreateTicketRequest>, CreateTicketValidator>();
        services.AddSingleton<IValidator<UpdateTicketRequest>, UpdateTicketValidator>();
        services.AddSingleton<IValidator<ChangeTicketStatusRequest>, ChangeTicketStatusValidator>();
        services.AddSingleton<IValidator<CreateCommentRequest>, CreateCommentValidator>();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICommentService, CommentService>();
        return services;
    }
}
