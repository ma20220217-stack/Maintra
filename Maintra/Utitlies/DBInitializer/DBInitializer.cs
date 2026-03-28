using Maintra.DataAccess;
using Maintra.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Maintra.Utitlies.DBInitializer
{
    public class DBInitializer : IDBInitializer
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DBInitializer> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public DBInitializer(ApplicationDbContext Context, ILogger<DBInitializer> logger,
            RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _context = Context;
            _logger = logger;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public void Initialize()
        {
            try
            {
                if (_context.Database.GetPendingMigrations().Any())
                    _context.Database.Migrate();
                if (_roleManager.Roles.IsNullOrEmpty())
                {
                    _roleManager.CreateAsync(new(SD.Role_SuperAdmin)).GetAwaiter().GetResult();

                    _roleManager.CreateAsync(new(SD.Role_Admin)).GetAwaiter().GetResult();
                    _roleManager.CreateAsync(new(SD.Role_Customer)).GetAwaiter().GetResult();
                    _roleManager.CreateAsync(new(SD.Role_Provider)).GetAwaiter().GetResult();
                    _userManager.CreateAsync(new ApplicationUser
                    {
                        UserName = "superadmin",
                        Email = "superadmin@gmail.com",
                        EmailConfirmed = true,
                        FirstName = "Super",
                        LastName = "Admin",
                    }, "Admin123$").GetAwaiter().GetResult();
                    var user = _userManager.FindByNameAsync("superadmin").GetAwaiter().GetResult();
                    _userManager.AddToRoleAsync(user!, SD.Role_SuperAdmin).GetAwaiter().GetResult();
                }
                }
            catch (Exception ex)
            {
                _logger.LogError( $"An error occurred while initializing the database.{ex.Message}");

            }
        }
    }
}