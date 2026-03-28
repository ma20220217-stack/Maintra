using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.Utitlies;
using Maintra.ViewModels;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintra.Areas.Technician.Controllers
{
    [Authorize(Roles = $"{SD.Role_SuperAdmin},{SD.Role_Admin},{SD.Role_Provider},{SD.Role_Technician}")]
    [Area("Technician")]
    public class TechnicianServiceController : Controller
    {
        private readonly IRepository<TechnicianService> _technicianServiceRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<Maintra.Models.Technician> _technicianRepository;

        public TechnicianServiceController(
            IRepository<TechnicianService> technicianServiceRepository,
            IRepository<Service> serviceRepository,
            IRepository<Maintra.Models.Technician> technicianRepository)
        {
            _technicianServiceRepository = technicianServiceRepository;
            _serviceRepository = serviceRepository;
            _technicianRepository = technicianRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var TechnicianService = await _technicianServiceRepository.GetAsync(
                includes: [e => e.Service],
                tracked: false,
                cancellationToken: cancellationToken);

            if (TechnicianService is null)
                return NotFound();

            return View(TechnicianService.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var services = await _serviceRepository.GetAsync(
                tracked: false,
                cancellationToken: cancellationToken);

            return View(new CreateTechnicianServiceVM
            {
                Services = services.AsEnumerable()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTechnicianServiceVM createTechnicianServiceVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var services = await _serviceRepository.GetAsync(
                    tracked: false,
                    cancellationToken: cancellationToken);

                createTechnicianServiceVM.Services = services.AsEnumerable();
                return View(createTechnicianServiceVM);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var technician = await _technicianRepository.GetOneAsync(
                p => p.ApplicationUserId == userId,
                tracked: false,
                cancellationToken: cancellationToken);

            if (technician is null)
                return Unauthorized();

            TechnicianService technicianService = createTechnicianServiceVM.Adapt<TechnicianService>();
            technicianService.TechnicianId = technician.Id;

            await _technicianServiceRepository.AddAsync(technicianService, cancellationToken);
            await _technicianServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Added Successfully";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var item = await _technicianServiceRepository.GetOneAsync(
                e => e.Id == id,
                includes: [e => e.Service],
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            var services = await _serviceRepository.GetAsync(
                tracked: false,
                cancellationToken: cancellationToken);

            var vm = item.Adapt<EditTechnicianServiceVM>();
            vm.Services = services.AsEnumerable();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditTechnicianServiceVM updateTechnicianServiceVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var services = await _serviceRepository.GetAsync(
                    tracked: false,
                    cancellationToken: cancellationToken);

                updateTechnicianServiceVM.Services = services.AsEnumerable();
                return View(updateTechnicianServiceVM);
            }

            var itemInDB = await _technicianServiceRepository.GetOneAsync(
                e => e.Id == updateTechnicianServiceVM.Id,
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

            TechnicianService technicianService = updateTechnicianServiceVM.Adapt<TechnicianService>();
            technicianService.TechnicianId = technician.Id;

            _technicianServiceRepository.Update(technicianService);
            await _technicianServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Updated Successfully";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var item = await _technicianServiceRepository.GetOneAsync(
                e => e.Id == id,
                tracked: false,
                cancellationToken: cancellationToken);

            if (item is null)
                return NotFound();

            _technicianServiceRepository.Delete(item);
            await _technicianServiceRepository.CommitAsync(cancellationToken);

            TempData["success-notification"] = "Deleted Successfully";

            return RedirectToAction("Index");
        }
    }
}

