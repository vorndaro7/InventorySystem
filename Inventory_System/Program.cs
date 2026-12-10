
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using InventorySystem.Data;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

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
.AddEntityFrameworkStores<ApplicationDbContext>();

// Require a signed-in user for application pages; Identity login and registration pages opt out.
builder.Services.AddAuthorization(options =>
{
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
builder.Services.AddRazorPages();


// ==========================================
// 4. BUILD THE APPLICATION
// ==========================================

var app = builder.Build();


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


// ==========================================
// 7. RUN APPLICATION
// ==========================================

app.Run();
