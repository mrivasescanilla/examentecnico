using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDesk.Infrastructure.Persistence;

// Mismas tablas, columnas y restricciones que Examen.sql. SQLite no aplica los largos
// máximos por sí mismo, por eso se declaran como CHECK.

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User", table =>
        {
            table.HasCheckConstraint("CK_User_Email", Sql.Length("Email", 1, FieldLimits.EmailMax));
            table.HasCheckConstraint("CK_User_DisplayName",
                Sql.Length("DisplayName", FieldLimits.DisplayNameMin, FieldLimits.DisplayNameMax));
        });
        builder.Property(u => u.Email).HasMaxLength(FieldLimits.EmailMax).UseCollation("NOCASE");
        builder.Property(u => u.DisplayName).HasMaxLength(FieldLimits.DisplayNameMax);
        builder.HasIndex(u => u.Email).IsUnique();
    }
}

internal class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Ticket", table =>
        {
            table.HasCheckConstraint("CK_Ticket_Title",
                Sql.Length("Title", FieldLimits.TitleMin, FieldLimits.TitleMax));
            table.HasCheckConstraint("CK_Ticket_Description",
                Sql.Length("Description", FieldLimits.DescriptionMin, FieldLimits.DescriptionMax));
            table.HasCheckConstraint("CK_Ticket_Priority", Sql.In<TicketPriority>("Priority"));
            table.HasCheckConstraint("CK_Ticket_Status", Sql.In<TicketStatus>("Status"));
        });
        builder.Property(t => t.Title).HasMaxLength(FieldLimits.TitleMax);
        builder.Property(t => t.Description).HasMaxLength(FieldLimits.DescriptionMax);
        builder.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.UpdatedAt).IsConcurrencyToken();
        builder.Property(t => t.CreatedById).HasColumnName("CreatedBy");
        builder.HasOne(t => t.CreatedBy).WithMany()
            .HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(t => t.Status);
    }
}

internal class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comment", table => table.HasCheckConstraint("CK_Comment_Text",
            Sql.Length("Text", FieldLimits.CommentTextMin, FieldLimits.CommentTextMax)));
        builder.Property(c => c.Text).HasMaxLength(FieldLimits.CommentTextMax);
        builder.Property(c => c.CreatedById).HasColumnName("CreatedBy");
        builder.HasOne<Ticket>().WithMany()
            .HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(c => c.CreatedBy).WithMany()
            .HasForeignKey(c => c.CreatedById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal static class Sql
{
    public static string Length(string column, int min, int max) =>
        $"length(\"{column}\") BETWEEN {min} AND {max}";

    public static string In<TEnum>(string column) where TEnum : struct, Enum =>
        $"\"{column}\" IN ({string.Join(", ", Enum.GetNames<TEnum>().Select(name => $"'{name}'"))})";
}
