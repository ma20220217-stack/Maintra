using Maintra.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Maintra.DataAccess
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
     

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<ApplicationUserOTP> ApplicationUserOTP { get; set; }
        //public DbSet<User> user { get; set; }
        public DbSet<UserAddress> userAddress { get; set; }
        public DbSet<ApplicationUser> applicationUsers { get; set; }
        public DbSet<UserProfile> userProfile { get; set; }
        public DbSet<UserFavoriteProvider> userFavoriteProvider { get; set; }
        public DbSet<Provider> provider { get; set; }
        public DbSet<ProviderProfile> providerProfile { get; set; }
        public DbSet<ProviderGallery> providerGallery { get; set; }
        public DbSet<Service> Service { get; set; }
        public DbSet<ProviderCoverageArea>ProviderCoverageArea { get; set; }
        public DbSet<CoverageArea> CoverageArea { get; set; }
        public DbSet<ProviderService> ProviderService { get; set; }
        public DbSet<ProviderSocialLink>ProviderSocialLink { get; set; }
        public DbSet<ProviderTechnician>ProviderTechnician { get; set; }
        public DbSet<Technician> Technician { get; set; }
        public DbSet<TechnicianProfile> TechnicianProfile { get; set; }
        public DbSet<TechnicianCoverageArea> TechnicianCoverageArea { get; set; }
        public DbSet<TechnicianGallery> TechnicianGallery { get; set; }
        public DbSet<TechnicianService> TechnicianService { get; set; }
        public DbSet<TechnicianSocialLink> TechnicianSocialLink { get; set; }
        public DbSet<UserFavoriteTechnician> userFavoriteTechnician { get; set; }
        public DbSet<Request> Request { get; set; }
        public DbSet<Quote> Quote { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<Location> Location { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FacilityManagementMaintra;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        //    }
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "tech-role-id-001",
                Name = "Technician",
                NormalizedName = "TECHNICIAN",
                ConcurrencyStamp = "static-stamp-technician-123"
            },
            new IdentityRole
            {
                Id = "admin-role-id-002",
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "static-stamp-admin-456"
            }
        );

            modelBuilder.Entity<Service>().HasData(
        new Service { Id = 1, Name = "HVAC & Air Conditioning" },
        new Service { Id = 2, Name = "Electrical Services" },
        new Service { Id = 3, Name = "Plumbing & Water Systems" },
        new Service { Id = 4, Name = "Cleaning Services" },
        new Service { Id = 5, Name = "Painting & Decoration" },
        new Service { Id = 6, Name = "Carpentry & Woodwork" },
        new Service { Id = 7, Name = "Security Systems" },
        new Service { Id = 8, Name = "Landscaping & Gardens" },
        new Service { Id = 9, Name = "General Maintenance" }
    );

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        
        
        }
    }
}
