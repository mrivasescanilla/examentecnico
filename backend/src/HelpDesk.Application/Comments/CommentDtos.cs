using FluentValidation;
using HelpDesk.Application.Common;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Rules;

namespace HelpDesk.Application.Comments;

public record CreateCommentRequest
{
    /// <summary>Texto del comentario, entre 2 y 1000 caracteres.</summary>
    /// <example>Ya estamos revisando el problema.</example>
    public string? Text { get; init; }
}

public record CommentResponse(int Id, int TicketId, string Text, DateTime CreatedAt, string CreatedBy)
{
    public static CommentResponse From(Comment comment) => new(
        comment.Id, comment.TicketId, comment.Text, comment.CreatedAt, comment.CreatedBy.Email);
}

public class CreateCommentValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentValidator()
    {
        RuleFor(x => x.Text).RequiredText(FieldLimits.CommentTextMin, FieldLimits.CommentTextMax);
    }
}
