using ADB.DAL.Database;
using ADB.DAL.Extends;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public void ConfigureServices(IServiceCollection services)
{
    // ... (gardez vos injections de Repo) ...

    // 1. CONFIGURATION IDENTITY (NE PAS RAJOUTER AddAuthentication APRÈS)
    services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 3;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AdminDashboardContext>()
    .AddDefaultTokenProviders();

    // 2. CONFIGURATION UNIQUE DU COOKIE
    services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Signin";
        options.AccessDeniedPath = "/Account/Signin";
        options.Cookie.Name = "ADB_Auth_Cookie"; // Nom unique pour éviter les conflits
        options.SlidingExpiration = true;
    });
}