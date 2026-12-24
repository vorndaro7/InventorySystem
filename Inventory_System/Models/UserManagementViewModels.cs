using System.ComponentModel.DataAnnotations;

namespace Inventory_System.Models;

public sealed class UserManagementViewModel
{
    public List<UserManagementRow> Users { get; init; } = [];
    public int TotalUsers { get; init; }
    public int Admins { get; init; }
    public int Staff { get; init; }
    public int Viewers { get; init; }
    public string? Search { get; init; }
    public int Page { get; init; }
    public int PageCount { get; init; }
}

public sealed class UserManagementRow
{
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = "Viewer";
    public bool Locked { get; init; }
}

public sealed class CreateUserInput
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "Viewer";
}
