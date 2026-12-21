namespace Inventory_System.Models;

public sealed class HeaderUserViewModel
{
    public string DisplayName { get; init; } = string.Empty;
    public string Initials { get; init; } = "?";
    public string RoleName { get; init; } = "Member";
    public string Email { get; init; } = string.Empty;
    public string GreetingWord { get; init; } = string.Empty;
    public int AlertCount { get; init; }
}
