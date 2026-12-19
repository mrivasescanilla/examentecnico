namespace HelpDesk.Domain.Entities;

public class User
{
    private User() { }

    public User(string email, string displayName)
    {
        Email = email;
        DisplayName = displayName;
    }

    public int Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
}
