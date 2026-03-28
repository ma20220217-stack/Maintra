using Maintra.API.Reports;
using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.Utitlies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Maintra.Areas.Admin.Contrallers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin}")]

    public class UserManagementController : Controller
    {
        private readonly IRepository<ApplicationUser> _userRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementController(
            IRepository<ApplicationUser> userRepo, UserManager<ApplicationUser> userManager)
        {
            _userRepo = userRepo;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _userRepo.GetAsync(
                tracked: false
            );

            return View(users);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userRepo.GetOneAsync(u => u.Id == id);

            if (user != null)
            {
                _userRepo.Delete(user);
                await _userRepo.CommitAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet(template: "Report")]
        public IActionResult GenerateReport()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var users = _userManager.Users.ToList();
            var report = new SampleReport(users);

            var stream = new MemoryStream();
            report.GeneratePdf(stream);

            stream.Position = 0; 

            return File(stream, contentType: "application/pdf", fileDownloadName: "userReport.pdf");
        }
    }
}
