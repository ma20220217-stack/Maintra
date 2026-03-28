using Maintra.DataAccess;
using Maintra.Models;
using Maintra.Repositories;
using Maintra.Utitlies;
using Maintra.Repositories.IRepositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Maintra
{
    public static class AppConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services, string connection, IWebHostEnvironment environment)
        {
            
            services.AddDbContext<ApplicationDbContext>(option =>
            {
                option.UseSqlServer(connection);
            });

        
            services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Password.RequiredLength = 8;
                option.Password.RequireNonAlphanumeric = false;
                option.SignIn.RequireConfirmedEmail = false;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            services.AddAuthentication()
                .AddCookie(); 

            services.AddAuthorization();

            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 3;
                options.Password.RequiredUniqueChars = 1;
            });

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IRepository<Provider>, Repository<Provider>>();
            services.AddScoped<IRepository<ProviderProfile>, Repository<ProviderProfile>>();
            services.AddScoped<IRepository<ProviderService>, Repository<ProviderService>>();
            services.AddScoped<IRepository<ProviderCoverageArea>, Repository<ProviderCoverageArea>>();
            services.AddScoped<IRepository<ProviderGallery>, Repository<ProviderGallery>>();
            services.AddScoped<IRepository<ProviderSocialLink>, Repository<ProviderSocialLink>>();
            services.AddScoped<IRepository<CoverageArea>, Repository<CoverageArea>>();
            services.AddScoped<IRepository<Service>, Repository<Service>>();
            services.AddScoped<IRepository<Location>, Repository<Location>>();
            services.AddScoped<IRepository<Quote>, Repository<Quote>>();
            services.AddScoped<IRepository<Request>, Repository<Request>>();
            services.AddScoped<IRepository<Review>, Repository<Review>>();
            services.AddScoped<IRepository<Transaction>, Repository<Transaction>>();
            services.AddScoped<IRepository<UserFavoriteProvider>, Repository<UserFavoriteProvider>>();
            services.AddScoped<IRepository<UserProfile>, Repository<UserProfile>>();
            //services.AddScoped<IRepository<User>, Repository<User>>();
            services.AddScoped<IRepository<UserAddress>, Repository<UserAddress>>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            services.AddScoped<IRepository<TechnicianProfile>, Repository<TechnicianProfile>>();
            services.AddScoped<IRepository<TechnicianService>, Repository<TechnicianService>>();
            services.AddScoped<IRepository<TechnicianCoverageArea>, Repository<TechnicianCoverageArea>>();
            services.AddScoped<IRepository<TechnicianGallery>, Repository<TechnicianGallery>>();
            services.AddScoped<IRepository<TechnicianSocialLink>, Repository<TechnicianSocialLink>>();
            services.AddScoped<IRepository<UserFavoriteTechnician>, Repository<UserFavoriteTechnician>>();
            services.AddScoped<IRepository<Technician>, Repository<Technician>>();
        }
    }
}

