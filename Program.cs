using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tarea3.CrudLogin.Data;

namespace Tarea3.CrudLogin;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ---- DB (SQLite) ----
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        // ---- Identity ----
        builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        {
            // Para la tarea, desactivamos confirmación de cuenta (puedes activarlo luego)
            options.SignIn.RequireConfirmedAccount = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>();

        // MVC + Razor Pages (Identity UI)
        builder.Services.AddControllersWithViews();
        builder.Services.AddRazorPages();

        var app = builder.Build();

        // ---- Pipeline ----
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        // Archivos estáticos (css/js/img)
        app.UseStaticFiles();

        app.UseRouting();

        // *** IMPORTANTE: Autenticación antes de autorización ***
        app.UseAuthentication();
        app.UseAuthorization();

        // Rutas MVC
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        // Páginas de Identity (Login/Register/etc.)
        app.MapRazorPages();

        app.Run();
    }
}
