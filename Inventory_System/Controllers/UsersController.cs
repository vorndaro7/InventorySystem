using System.Security.Claims;
using System.Text.Json;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public sealed class UsersController : Controller
{
    private static readonly string[] AllowedRoles = ["Admin", "Staff", "Viewer"];
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UsersController> _logger;

    public UsersController(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<UsersController> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 20;
        page = Math.Max(1, page);
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var usersQuery = _context.Users.AsNoTracking();
        if (search is not null) usersQuery = usersQuery.Where(user => user.Email != null && user.Email.Contains(search));
        var total = await usersQuery.CountAsync();
        var roleCounts = await (from userRole in _context.UserRoles
            join role in _context.Roles on userRole.RoleId equals role.Id
            group role by role.Name into grouped
            select new { Role = grouped.Key, Count = grouped.Count() }).ToListAsync();
        var adminCount = roleCounts.Where(item => item.Role == "Admin").Sum(item => item.Count);
        var staffCount = roleCounts.Where(item => item.Role == "Staff").Sum(item => item.Count);
        var viewerCount = Math.Max(0, await _context.Users.CountAsync() - await _context.UserRoles.Select(item => item.UserId).Distinct().CountAsync());
        var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, pageCount);
        var users = await usersQuery.OrderBy(user => user.Email).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var ids = users.Select(user => user.Id).ToList();
        var roles = await (from userRole in _context.UserRoles
            join role in _context.Roles on userRole.RoleId equals role.Id
            where ids.Contains(userRole.UserId)
            select new { userRole.UserId, role.Name }).ToListAsync();

        ViewData["ActiveNav"] = "Users";
        ViewData["ProductCount"] = await _context.Products.CountAsync();
        return View(new UserManagementViewModel
        {
            Users = users.Select(user => new UserManagementRow
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault(item => item.UserId == user.Id)?.Name ?? "Viewer",
                Locked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            }).ToList(),
            TotalUsers = await _context.Users.CountAsync(), Admins = adminCount, Staff = staffCount, Viewers = viewerCount,
            Search = search, Page = page, PageCount = pageCount
        });
    }

    [HttpGet]
    public IActionResult Create() => RenderCreate(new CreateUserInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserInput input)
    {
        input.Email = input.Email?.Trim() ?? string.Empty;
        if (!AllowedRoles.Contains(input.Role)) ModelState.AddModelError(nameof(input.Role), "Choose Admin, Staff, or Viewer.");
        if (!ModelState.IsValid) return RenderCreate(input);
        var user = new IdentityUser { UserName = input.Email, Email = input.Email, EmailConfirmed = true };
        var created = await _userManager.CreateAsync(user, input.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return RenderCreate(input);
        }
        if (input.Role != "Viewer")
        {
            var assigned = await _userManager.AddToRoleAsync(user, input.Role);
            if (!assigned.Succeeded)
            {
                foreach (var error in assigned.Errors) ModelState.AddModelError(string.Empty, error.Description);
                return RenderCreate(input);
            }
        }
        await TryWriteAuditAsync("Created", user, null, input.Role);
        TempData["Notice"] = "User created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string userId, string role, string? search, int page = 1)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) == user.Id)
        {
            TempData["Error"] = "You cannot change your own role.";
            return RedirectToAction(nameof(Index), new { search, page });
        }
        if (!AllowedRoles.Contains(role))
        {
            TempData["Error"] = "Choose Admin, Staff, or Viewer.";
            return RedirectToAction(nameof(Index), new { search, page });
        }
        var currentRoles = await _userManager.GetRolesAsync(user);
        var currentRole = currentRoles.FirstOrDefault() ?? "Viewer";
        if (currentRole == role)
        {
            TempData["Notice"] = "The user already has that role.";
            return RedirectToAction(nameof(Index), new { search, page });
        }
        if (currentRoles.Contains("Admin") && role != "Admin" && await _userManager.GetUsersInRoleAsync("Admin") is { Count: <= 1 })
        {
            TempData["Error"] = "At least one Admin is required.";
            return RedirectToAction(nameof(Index), new { search, page });
        }
        var removed = await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removed.Succeeded) return RoleError(removed, search, page);
        if (role != "Viewer")
        {
            var added = await _userManager.AddToRoleAsync(user, role);
            if (!added.Succeeded) return RoleError(added, search, page);
        }
        await _userManager.UpdateSecurityStampAsync(user);
        await TryWriteAuditAsync("Updated", user, currentRole, role);
        TempData["Notice"] = "Role updated. The user must sign in again.";
        return RedirectToAction(nameof(Index), new { search, page });
    }

    private IActionResult RoleError(IdentityResult result, string? search, int page)
    {
        TempData["Error"] = string.Join(" ", result.Errors.Select(error => error.Description));
        return RedirectToAction(nameof(Index), new { search, page });
    }

    private async Task TryWriteAuditAsync(string action, IdentityUser target, string? oldRole, string newRole)
    {
        try
        {
            var actor = await _userManager.GetUserAsync(User);
            _context.AuditLogs.Add(new AuditLog
            {
                CreatedAt = DateTime.Now,
                UserId = actor?.Id,
                UserName = actor?.Email,
                Action = action,
                EntityName = "User",
                EntityLabel = target.Email ?? string.Empty,
                Changes = JsonSerializer.Serialize(new[] { new { field = "Role", old = oldRole, @new = newRole } })
            });
            await _context.SaveChangesAsync();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not write user audit entry for {TargetEmail}.", target.Email);
        }
    }

    private IActionResult RenderCreate(CreateUserInput input)
    {
        ViewData["ActiveNav"] = "Users";
        ViewData["ProductCount"] = _context.Products.Count();
        return View("Create", input);
    }
}
