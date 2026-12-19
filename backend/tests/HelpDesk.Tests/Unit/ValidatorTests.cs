using HelpDesk.Application.Comments;
using HelpDesk.Application.Tickets;

namespace HelpDesk.Tests.Unit;

public class ValidatorTests
{
    private static string Text(int length) => new('a', length);

    [Theory]
    [InlineData(4, false)]
    [InlineData(5, true)]
    [InlineData(120, true)]
    [InlineData(121, false)]
    public void Title_entre_5_y_120(int length, bool valid)
    {
        var request = new CreateTicketRequest { Title = Text(length), Description = Text(10) };
        Assert.Equal(valid, new CreateTicketValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(2000, true)]
    [InlineData(2001, false)]
    public void Description_entre_10_y_2000(int length, bool valid)
    {
        var request = new CreateTicketRequest { Title = Text(5), Description = Text(length) };
        Assert.Equal(valid, new CreateTicketValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(1000, true)]
    [InlineData(1001, false)]
    public void Text_de_comentario_entre_2_y_1000(int length, bool valid) =>
        Assert.Equal(valid,
            new CreateCommentValidator().Validate(new CreateCommentRequest { Text = Text(length) }).IsValid);

    [Fact]
    public void Un_emoji_cuenta_como_un_caracter_igual_que_en_SQLite()
    {
        // string.Length es 6, pero son 3 caracteres: la base lo rechazaría.
        var request = new CreateTicketRequest { Title = "😀😀😀", Description = Text(10) };
        Assert.False(new CreateTicketValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Se_rechazan_caracteres_de_control_pero_no_saltos_de_linea()
    {
        var validator = new CreateCommentValidator();
        Assert.False(validator.Validate(new CreateCommentRequest { Text = "hola\0mundo" }).IsValid);
        Assert.True(validator.Validate(new CreateCommentRequest { Text = "hola\nmundo" }).IsValid);
    }

    [Theory]
    [InlineData("Low", true)]
    [InlineData("critical", true)]
    [InlineData("Urgent", false)]
    [InlineData("1", false)]
    [InlineData("Low,High", false)]
    [InlineData("", false)]
    public void Priority_solo_acepta_nombres(string priority, bool valid)
    {
        var create = new CreateTicketRequest { Title = Text(5), Description = Text(10), Priority = priority };
        var update = new UpdateTicketRequest
        {
            Title = Text(5), Description = Text(10), Priority = priority, UpdatedAt = DateTimeOffset.UnixEpoch
        };
        Assert.Equal(valid, new CreateTicketValidator().Validate(create).IsValid);
        Assert.Equal(valid, new UpdateTicketValidator().Validate(update).IsValid);
    }

    [Fact]
    public void Priority_es_opcional_al_crear_y_obligatoria_al_editar()
    {
        Assert.True(new CreateTicketValidator()
            .Validate(new CreateTicketRequest { Title = Text(5), Description = Text(10) }).IsValid);
        Assert.False(new UpdateTicketValidator()
            .Validate(new UpdateTicketRequest
            {
                Title = Text(5), Description = Text(10), UpdatedAt = DateTimeOffset.UnixEpoch
            }).IsValid);
    }

    [Theory]
    [InlineData("\u200B\u200B\u200B\u200B\u200B", false)]
    [InlineData("Línea 1\nLínea 2", false)]
    [InlineData("Línea 1\u2028Línea 2", false)]
    [InlineData("👩‍💻 Falla", true)]
    public void Title_exige_texto_visible_en_una_sola_linea(string title, bool valid)
    {
        var request = new CreateTicketRequest { Title = title, Description = Text(10) };
        Assert.Equal(valid, new CreateTicketValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Description_admite_saltos_de_linea_pero_no_texto_invisible()
    {
        var validator = new CreateTicketValidator();
        Assert.True(validator.Validate(
            new CreateTicketRequest { Title = Text(5), Description = "Línea 1\nLínea 2" }).IsValid);
        Assert.False(validator.Validate(
            new CreateTicketRequest { Title = Text(5), Description = new string('\u200B', 10) }).IsValid);
    }
}
