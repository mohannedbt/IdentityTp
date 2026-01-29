using IdentityTP.Data;
using IdentityTP.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// MVC + Razor Views
// --------------------
builder.Services.AddControllersWithViews();

// Identity UI uses Razor Pages under /Areas/Identity
builder.Services.AddRazorPages();

// --------------------
// Database (MySQL - Pomelo)
// --------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// --------------------
// Identity
// --------------------
builder.Services
    .AddIdentity<ApplicationUser,IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true; // like in your TP
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Optional: configure Identity options (password/lockout/user)
builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityTP.Data.ApplicationDbContext>();

    if (!db.Produits.Any())
    {
        db.Produits.AddRange(
            new IdentityTP.Models.Produit { Id = Guid.NewGuid(), Name = "Clavier", Price = 50 },
            new IdentityTP.Models.Produit { Id = Guid.NewGuid(), Name = "Souris", Price = 25 },
            new IdentityTP.Models.Produit { Id = Guid.NewGuid(), Name = "Écran", Price = 400 }
        );
        db.SaveChanges();
    }
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var db2 = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    string[] roles = { "Admin", "User" };

    foreach (var r in roles)
        if (!await roleManager.RoleExistsAsync(r))
            await roleManager.CreateAsync(new IdentityRole(r));

    // OPTIONAL: make a specific email Admin
    var adminEmail = "admin@tp.com";
    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin != null && !await userManager.IsInRoleAsync(admin, "Admin"))
        await userManager.AddToRoleAsync(admin, "Admin");
}


   


// --------------------
// Middleware pipeline
// --------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // IMPORTANT for Identity
app.UseAuthorization();

// MVC routes (Razor Views controllers)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Identity Razor Pages (/Areas/Identity/...)
app.MapRazorPages();

app.Run();
