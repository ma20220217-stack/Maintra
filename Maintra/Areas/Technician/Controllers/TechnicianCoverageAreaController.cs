using System.Security.Claims;
using System.Threading.Tasks;
using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.ViewModels;
using Maintra.Utitlies;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintra.Areas.Technician.Controllers
{
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin},{SD.Role_Provider},{SD.Role_Technician}")]
    [Area("Technician")]
    public class TechnicianCoverageAreaController : Controller
    {
        private readonly IRepository<TechnicianCoverageArea> _technicianCoverageAreaRepository;
        private readonly IRepository<CoverageArea> _coverageAreaRepository;
        private readonly IRepository<Maintra.Models.Technician> _technicianRepository;

        public TechnicianCoverageAreaController(
            IRepository<TechnicianCoverageArea> technicianCoverageAreaRepository,
            IRepository<CoverageArea> coverageAreaRepository,
            IRepository<Maintra.Models.Technician> technicianRepository)
        {
            _technicianCoverageAreaRepository = technicianCoverageAreaRepository;
            _coverageAreaRepository = coverageAreaRepository;
            _technicianRepository = technicianRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var TechnicianCoverageAreas = await _technicianCoverageAreaRepository.GetAsync(
                includes: [e => e.CoverageArea],
                tracked: false,
                cancellationToken: cancellationToken);

            if (TechnicianCoverageAreas is null)
                return NotFound();

            return View(TechnicianCoverageAreas.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(new CreateTechnicianCoverageAreaVM
            {
                CoverageAreas = coverageAreas.AsEnumerable()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTechnicianCoverageAreaVM createTechnicianCoverageAreaVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
                createTechnicianCoverageAreaVM.CoverageAreas = coverageAreas.AsEnumerable();
                return View(createTechnicianCoverageAreaVM);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var technician = await _technicianRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (technician is null)
                return Unauthorized();

            TechnicianCoverageArea technicianCoverageArea = createTechnicianCoverageAreaVM.Adapt<TechnicianCoverageArea>();
            technicianCoverageArea.TechnicianId = technician.Id;

            await _technicianCoverageAreaRepository.AddAsync(technicianCoverageArea, cancellationToken);
            await _technicianCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Added Successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> update(int id, CancellationToken cancellationToken)
        {
            var item = await _technicianCoverageAreaRepository.GetOneAsync(
                e => e.Id == id,
                includes: [e => e.CoverageArea],
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var vm = item.Adapt<EditTechnicianCoverageAreaVM>();
            vm.CoverageAreas = coverageAreas.AsEnumerable();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> update(EditTechnicianCoverageAreaVM EditTechnicianCoverageAreaVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
                EditTechnicianCoverageAreaVM.CoverageAreas = coverageAreas.AsEnumerable();
                return View(EditTechnicianCoverageAreaVM);
            }

            var itemInDB = await _technicianCoverageAreaRepository.GetOneAsync(
                e => e.Id == EditTechnicianCoverageAreaVM.Id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (itemInDB is null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var technician = await _technicianRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (technician is null)
                return Unauthorized();

            TechnicianCoverageArea technicianCoverageArea = EditTechnicianCoverageAreaVM.Adapt<TechnicianCoverageArea>();
            technicianCoverageArea.TechnicianId = technician.Id;

            _technicianCoverageAreaRepository.Update(technicianCoverageArea);
            await _technicianCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Updated Successfully";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var item = await _technicianCoverageAreaRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            _technicianCoverageAreaRepository.Delete(item);
            await _technicianCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}
