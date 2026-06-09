using LibraryManagementSystem.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = true)

    // Добавя support за Roles
    .AddRoles<IdentityRole>()

    // Свързва Identity с database-а
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// =========================
// CREATE ROLES + ADMIN USER
// =========================

// Създаваме scope
using (var scope = app.Services.CreateScope())
{
    // Взимаме services
    var services = scope.ServiceProvider;

    // Role manager
    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    // User manager
    var userManager =
        services.GetRequiredService<UserManager<IdentityUser>>();

    // =========================
    // ADMIN ROLE
    // =========================
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(
            new IdentityRole("Admin"));
    }

    // =========================
    // USER ROLE
    // =========================
    if (!await roleManager.RoleExistsAsync("User"))
    {
        await roleManager.CreateAsync(
            new IdentityRole("User"));
    }

    // =========================
    // CREATE ADMIN ACCOUNT
    // =========================

    // Admin email
    string adminEmail = "admin@library.com";

    // Търсим admin user
    var adminUser =
        await userManager.FindByEmailAsync(adminEmail);

    // Ако не съществува
    if (adminUser == null)
    {
        var newAdmin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(
            newAdmin,
            "Admin123!");

        // Ако user-ът е създаден успешно
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(
                newAdmin,
                "Admin");
        }
    }
}

app.Run();
