using Maintra.Repositories;
using Maintra.Repositories.IRepositories;
using Maintra.Utitlies.DBInitializer;
using Maintra;
using Microsoft.EntityFrameworkCore;

namespace Maintra
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Server=.;Database=Maintra;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true";

            // Register all configs (DbContext, Identity, Repositories, Email)
            builder.Services.RegisterConfig(connectionString, builder.Environment);

            builder.Services.AddScoped<IDBInitializer, DBInitializer>();



            // Controllers فقط (بدون Localization)
            builder.Services.AddControllersWithViews();

            // Session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider.GetService<IDBInitializer>();
            service!.Initialize();

            // Middleware pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
