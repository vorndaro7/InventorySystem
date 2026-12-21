
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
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
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        serverVersion
    )
);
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
    options.Conventions.AuthorizePage("/Account/Register", "AdminOnly");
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
    app.MapGet("/dev/reset-admin", () => Results.Content("""
        <!doctype html><html><body>
        <h1>Reset admin password</h1>
        <form method="post" action="/dev/reset-admin">
            <label>New password <input name="password" type="password" minlength="6" required /></label>
            <button type="submit">Reset password</button>
        </form>
        </body></html>
        """, "text/html")).AllowAnonymous();

    app.MapPost("/dev/reset-admin", async (HttpRequest request, UserManager<IdentityUser> userManager) =>
    {
        var form = await request.ReadFormAsync();
        var password = form["password"].ToString();
        if (password.Length < 6)
        {
            return Results.BadRequest("Password must be at least 6 characters.");
        }

        var user = await userManager.FindByEmailAsync("admin@gmail.com");
        if (user is null)
        {
            return Results.NotFound("The admin account was not found.");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, password);
        return result.Succeeded
            ? Results.Content("Admin password reset successfully. You may close this page and sign in.", "text/plain")
            : Results.BadRequest(string.Join(" ", result.Errors.Select(error => error.Description)));
    }).AllowAnonymous();
}


// ==========================================
// 7. RUN APPLICATION
// ==========================================

app.Run();
