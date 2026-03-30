using System.Security.Claims;
using System.Threading.Tasks;
using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.ViewModels;
using Maintra.Utitlies;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintra.Areas.Provider.Controllers
{
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin},{SD.Role_Provider}")]
    [Area("Provider")]
    public class ProviderCoverageAreaController : Controller
    {
        private readonly IRepository<ProviderCoverageArea> _providerCoverageAreaRepository;
        private readonly IRepository<CoverageArea> _coverageAreaRepository;
        private readonly IRepository<Maintra.Models.Provider> _providerRepository;

        public ProviderCoverageAreaController(
            IRepository<ProviderCoverageArea> providerCoverageAreaRepository,
            IRepository<CoverageArea> coverageAreaRepository,
            IRepository<Maintra.Models.Provider> providerRepository)
        {
            _providerCoverageAreaRepository = providerCoverageAreaRepository;
            _coverageAreaRepository = coverageAreaRepository;
            _providerRepository = providerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var ProviderCoverageAreas = await _providerCoverageAreaRepository.GetAsync(
                includes: [e => e.CoverageArea],
                tracked: false,
                cancellationToken: cancellationToken);

            if (ProviderCoverageAreas is null)
                return NotFound();

            return View(ProviderCoverageAreas.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(new CreateProviderCoverageAreaVM
            {
                CoverageAreas = coverageAreas.AsEnumerable()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProviderCoverageAreaVM createProviderCoverageAreaVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
                createProviderCoverageAreaVM.CoverageAreas = coverageAreas.AsEnumerable();
                return View(createProviderCoverageAreaVM);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var provider = await _providerRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (provider is null)
                return Unauthorized();

            ProviderCoverageArea providerCoverageArea = createProviderCoverageAreaVM.Adapt<ProviderCoverageArea>();
            providerCoverageArea.ProviderId = provider.Id;

            await _providerCoverageAreaRepository.AddAsync(providerCoverageArea, cancellationToken);
            await _providerCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Added Successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var item = await _providerCoverageAreaRepository.GetOneAsync(
                e => e.Id == id,
                includes: [e => e.CoverageArea],
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var vm = item.Adapt<EditProviderCoverageAreaVM>();
            vm.CoverageAreas = coverageAreas.AsEnumerable();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditProviderCoverageAreaVM EditProviderCoverageAreaVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var coverageAreas = await _coverageAreaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
                EditProviderCoverageAreaVM.CoverageAreas = coverageAreas.AsEnumerable();
                return View(EditProviderCoverageAreaVM);
            }

            var itemInDB = await _providerCoverageAreaRepository.GetOneAsync(
                e => e.Id == EditProviderCoverageAreaVM.Id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (itemInDB is null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var provider = await _providerRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (provider is null)
                return Unauthorized();

            ProviderCoverageArea providerCoverageArea = EditProviderCoverageAreaVM.Adapt<ProviderCoverageArea>();
            providerCoverageArea.ProviderId = provider.Id;

            _providerCoverageAreaRepository.Update(providerCoverageArea);
            await _providerCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Updated Successfully";
            return RedirectToAction("Index");
        }
     
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var item = await _providerCoverageAreaRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            _providerCoverageAreaRepository.Delete(item);
            await _providerCoverageAreaRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}
