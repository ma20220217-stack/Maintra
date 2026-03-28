using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.Utitlies;
using Maintra.ViewModels;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintra.Areas.Provider.Controllers
{
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin},{SD.Role_Provider}")]
    [Area("Provider")]
    public class ProviderServiceController : Controller
    {
        private readonly IRepository<ProviderService> _providerServiceRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<Maintra.Models.Provider> _providerRepository;

        public ProviderServiceController(
            IRepository<ProviderService> providerServiceRepository,
            IRepository<Service> serviceRepository,
            IRepository<Maintra.Models.Provider> providerRepository)
        {
            _providerServiceRepository = providerServiceRepository;
            _serviceRepository = serviceRepository;
            _providerRepository = providerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var ProviderService = await _providerServiceRepository.GetAsync(
                includes: [e => e.Service],
                tracked: false,
                cancellationToken: cancellationToken);

            if (ProviderService is null)
                return NotFound();

            return View(ProviderService.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var services = await _serviceRepository.GetAsync(
                tracked: false,
                cancellationToken: cancellationToken);

            return View(new CreateProviderServiceVM
            {
                Services = services.AsEnumerable()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProviderServiceVM createProviderServiceVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var services = await _serviceRepository.GetAsync(
                    tracked: false,
                    cancellationToken: cancellationToken);

                createProviderServiceVM.Services = services.AsEnumerable();
                return View(createProviderServiceVM);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var provider = await _providerRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (provider is null)
                return Unauthorized();

            ProviderService providerService = createProviderServiceVM.Adapt<ProviderService>();
            providerService.ProviderId = provider.Id;

            await _providerServiceRepository.AddAsync(providerService, cancellationToken);
            await _providerServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Added Successfully";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var item = await _providerServiceRepository.GetOneAsync(
                e => e.Id == id,
                includes: [e => e.Service],
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            var services = await _serviceRepository.GetAsync(
                tracked: false,
                cancellationToken: cancellationToken);

            var vm = item.Adapt<EditProviderServiceVM>();
            vm.Services = services.AsEnumerable();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditProviderServiceVM updateProviderServiceVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var services = await _serviceRepository.GetAsync(
                    tracked: false,
                    cancellationToken: cancellationToken);

                updateProviderServiceVM.Services = services.AsEnumerable();
                return View(updateProviderServiceVM);
            }

            var itemInDB = await _providerServiceRepository.GetOneAsync(
                e => e.Id == updateProviderServiceVM.Id,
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

            ProviderService providerService = updateProviderServiceVM.Adapt<ProviderService>();
            providerService.ProviderId = provider.Id;

            _providerServiceRepository.Update(providerService);
            await _providerServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Updated Successfully";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var item = await _providerServiceRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            _providerServiceRepository.Delete(item);
            await _providerServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Deleted Successfully";

            return RedirectToAction("Index");
        }
    }
}

