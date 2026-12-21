using System.Globalization;
using System.Security.Claims;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Services;

public sealed class HeaderUserFactory
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public HeaderUserFactory(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<HeaderUserViewModel?> CreateAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true) return null;
        var user = await _userManager.GetUserAsync(principal);
        if (user is null) return null;
        var email = user.Email ?? string.Empty;
        var words = (email.Split('@', 2)[0].Replace('.', ' ').Replace('_', ' '))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var displayName = string.Join(' ', words.Select(word => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(word.ToLowerInvariant())));
        var initials = string.Concat(displayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(word => char.ToUpperInvariant(word[0])));
        var roles = await _userManager.GetRolesAsync(user);
        var hour = DateTime.Now.Hour;
        return new HeaderUserViewModel
        {
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Member" : displayName,
            Initials = string.IsNullOrWhiteSpace(initials) ? "?" : initials,
            RoleName = roles.FirstOrDefault() ?? "Member",
            Email = email,
            GreetingWord = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening",
            AlertCount = await _context.Products.CountAsync(product => product.Units <= product.LowStockThreshold)
        };
    }
}
