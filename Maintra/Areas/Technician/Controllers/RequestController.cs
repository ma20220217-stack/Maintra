using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.Utitlies;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintra.Areas.Technician.Controllers
{
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin},{SD.Role_Provider},{SD.Role_Technician}")]
    [Area("Technician")]
    public class RequestController : Controller
    {
        private readonly IRepository<Request> _requestRepository;

        public RequestController(

            IRepository<Request> requestRepository)
        {
            _requestRepository = requestRepository;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var requests = await _requestRepository.GetAsync(
                includes: [e => e.ApplicationUser, e => e.Service, e => e.Location],
                tracked: false,
                cancellationToken: cancellationToken);
            if (requests is null)
                return NotFound();
            return View(requests.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var item = await _requestRepository.GetOneAsync(
                e => e.Id == id,
                includes: [e => e.ApplicationUser, e => e.Service, e => e.Location],
                tracked: false,
                cancellationToken: cancellationToken);
            if (item is null)
                return NotFound();
            return View(item);
        }


        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var item = await _requestRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);
            if (item is null)
                return NotFound();
            _requestRepository.Delete(item);
            await _requestRepository.CommitAsync(cancellationToken);
            TempData["success-notification"] = "Quote deleted successfully";
            return RedirectToAction("Index");
        }

    }
}