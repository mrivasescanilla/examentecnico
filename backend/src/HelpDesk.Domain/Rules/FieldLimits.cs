namespace HelpDesk.Domain.Rules;

/// <summary>Largos permitidos. Los usan tanto los validadores como las restricciones de la base.</summary>
public static class FieldLimits
{
    public const int TitleMin = 5;
    public const int TitleMax = 120;
    public const int DescriptionMin = 10;
    public const int DescriptionMax = 2000;
    public const int CommentTextMin = 2;
    public const int CommentTextMax = 1000;
    public const int EmailMax = 256;
    public const int DisplayNameMin = 2;
    public const int DisplayNameMax = 100;
}
