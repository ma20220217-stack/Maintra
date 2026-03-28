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
    public class QuoteController : Controller
    {
        private readonly IRepository<Quote> _quoteRepository;
        private readonly IRepository<Request> _requestRepository;
        private readonly IRepository<Maintra.Models.Technician> _technicianRepository;

        public QuoteController(
            IRepository<Quote> quoteRepository,
            IRepository<Request> requestRepository,
            IRepository<Maintra.Models.Technician> technicianRepository)
        {
            _quoteRepository = quoteRepository;
            _requestRepository = requestRepository;
            _technicianRepository = technicianRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var quotes = await _quoteRepository.GetAsync(
                includes: [e => e.Request.ApplicationUser, e => e.Technician],
                tracked: false,
                cancellationToken: cancellationToken);

            if (quotes is null)
                return NotFound();

            return View(quotes.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id, CancellationToken cancellationToken)
        {
            var request = await _requestRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (request is null)
                return NotFound();

            return View(new QuoteVM
            {
                RequestId = request.Id
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuoteVM quoteVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(quoteVM);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var technician = await _technicianRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (technician is null)
                return Unauthorized();

            Quote quote = quoteVM.Adapt<Quote>();
            quote.TechnicianId = technician.Id;
            quote.quoteStatuse = QuoteStatuse.pending;

            await _quoteRepository.AddAsync(quote, cancellationToken);
            await _quoteRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Quote added successfully";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var quote = await _quoteRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);
            if (quote is null)
                return NotFound();
            _quoteRepository.Delete(quote);
            await _quoteRepository.CommitAsync(cancellationToken);
            TempData["success-notification"] = "Quote deleted successfully";
            return RedirectToAction("Index");
        }
    }
}