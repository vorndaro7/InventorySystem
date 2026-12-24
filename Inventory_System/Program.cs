
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Net;
using Microsoft.EntityFrameworkCore;
using InventorySystem.Data;
using Inventory_System.Services;

var builder = WebApplication.CreateBuilder(args);

var defaultCulture = CultureInfo.GetCultureInfo("en-US");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(defaultCulture);
    options.SupportedCultures = [defaultCulture];
    options.SupportedUICultures = [defaultCulture];
});

// ==========================================
// 1. DATABASE CONNECTION CONFIGURATION
// ==========================================

// Get the connection string from appsettings.json
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found."
    );

// Connect Entity Framework Core to MySQL
var serverVersion = ServerVersion.AutoDetect(connectionString);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditSaveChangesInterceptor>();
builder.Services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
{
    options.UseMySql(connectionString, serverVersion);
    options.AddInterceptors(serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>());
});
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<HeaderUserFactory>();

// Show database errors during development
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


// ==========================================
// 2. IDENTITY AUTHENTICATION CONFIGURATION
// ==========================================

// Configure user registration, login and password rules
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    // Users don't need email confirmation to log in
    options.SignIn.RequireConfirmedAccount = false;

    // Password requirements
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

// Require a signed-in user for application pages; Identity login and registration pages opt out.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("StaffOrAdmin", policy => policy.RequireRole("Admin", "Staff"));
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});


// ==========================================
// 3. MVC AND RAZOR PAGES CONFIGURATION
// ==========================================

// Enable MVC Controllers and Views
builder.Services.AddControllersWithViews();

// Enable Razor Pages (required for Identity UI)
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaPage("Identity", "/Account/Register", "AdminOnly");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Login");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Logout");
});


// ==========================================
// 4. BUILD THE APPLICATION
// ==========================================

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    foreach (var role in new[] { "Admin", "Staff" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var admin = await userManager.FindByEmailAsync("admin@gmail.com");
    if (admin is not null && !await userManager.IsInRoleAsync(admin, "Admin"))
    {
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}


// ==========================================
// 5. HTTP REQUEST PIPELINE
// ==========================================

if (app.Environment.IsDevelopment())
{
    // Show detailed migration and database error information
    app.UseMigrationsEndPoint();
}
else
{
    // Handle errors in production
    app.UseExceptionHandler("/Home/Error");

    // Enable HTTP Strict Transport Security
    app.UseHsts();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Serve CSS, JavaScript and image files
app.UseStaticFiles();

// Enable routing
app.UseRouting();

app.UseRequestLocalization();

// Enable user authentication (Login / Logout)
app.UseAuthentication();

// Enable authorization (Protect pages)
app.UseAuthorization();


// ==========================================
// 6. ROUTE CONFIGURATION
// ==========================================

// Configure the default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Map Identity Razor Pages (Register / Login / Logout)
app.MapRazorPages();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/dev/reset-admin", (HttpContext context, IAntiforgery antiforgery) =>
    {
        if (!IsLoopbackRequest(context))
        {
            return Results.NotFound();
        }

        var tokens = antiforgery.GetAndStoreTokens(context);
        var page = """
            <!doctype html>
            <html lang="en">
            <head><meta charset="utf-8"><title>Reset admin password</title></head>
            <body>
                <h1>Reset admin password</h1>
                <form method="post" action="/dev/reset-admin">
                    <input name="__RequestVerificationToken" type="hidden" value="__TOKEN__">
                    <label>New password <input name="password" type="password" autocomplete="new-password" minlength="6" required></label><br>
                    <button type="submit">Reset password</button>
                </form>
            </body>
            </html>
            """;
        return Results.Content(page.Replace("__TOKEN__", tokens.RequestToken, StringComparison.Ordinal), "text/html");
    });

    app.MapPost("/dev/reset-admin", async (HttpContext context, IAntiforgery antiforgery, UserManager<IdentityUser> userManager) =>
    {
        if (!IsLoopbackRequest(context))
        {
            return Results.NotFound();
        }

        try
        {
            await antiforgery.ValidateRequestAsync(context);
        }
        catch (AntiforgeryValidationException)
        {
            return Results.BadRequest("The form expired. Reload the page and try again.");
        }

        var form = await context.Request.ReadFormAsync();
        var password = form["password"].ToString();
        var user = await userManager.FindByEmailAsync("admin@gmail.com");
        if (user is null)
        {
            return Results.NotFound("The admin account was not found.");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, password);
        return result.Succeeded
            ? Results.Content("Admin password reset.", "text/plain")
            : Results.BadRequest(string.Join(" ", result.Errors.Select(error => error.Description)));
    });
}

static bool IsLoopbackRequest(HttpContext context)
{
    var remoteAddress = context.Connection.RemoteIpAddress;
    return remoteAddress is not null && IPAddress.IsLoopback(remoteAddress);
}

// ==========================================
// 7. RUN APPLICATION
// ==========================================

app.Run();
