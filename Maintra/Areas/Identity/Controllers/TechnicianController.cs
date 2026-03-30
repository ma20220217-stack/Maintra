
using Maintra.DataAccess;
using Maintra.Models;
using Maintra.Repositories.IRepositories;
using Maintra.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Json;

namespace Maintra.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class TechnicianController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRepository<Maintra.Models.Technician> _TechnicianRepository;
        private readonly IRepository<TechnicianProfile> _TechnicianProfileRepository;
        private readonly IRepository<TechnicianGallery> _TechnicianGalleryRepository;
        private readonly IRepository<TechnicianSocialLink> _TechnicianSocialLinkRepository;
        private readonly IRepository<TechnicianService> _TechnicianServiceRepository;
        private readonly IRepository<TechnicianCoverageArea> _TechnicianCoverageAreaRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<CoverageArea> _coverageAreaRepository;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TechnicianController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IRepository<Maintra.Models.Technician> TechnicianRepository,
            IRepository<TechnicianProfile> TechnicianProfileRepository,
            IRepository<TechnicianService> TechnicianServiceRepository,
            IRepository<TechnicianGallery> TechnicianGalleryRepository,
            IRepository<TechnicianSocialLink> TechnicianSocialLinkRepository,
            IRepository<TechnicianCoverageArea> TechnicianCoverageAreaRepository,
            IRepository<Service> serviceRepository,
            IRepository<CoverageArea> coverageAreaRepository,
            IWebHostEnvironment webHostEnvironment,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _TechnicianRepository = TechnicianRepository;
            _TechnicianProfileRepository = TechnicianProfileRepository;
            _TechnicianServiceRepository = TechnicianServiceRepository;
            _TechnicianGalleryRepository = TechnicianGalleryRepository;
            _TechnicianSocialLinkRepository = TechnicianSocialLinkRepository;
            _TechnicianCoverageAreaRepository = TechnicianCoverageAreaRepository;
            _serviceRepository = serviceRepository;
            _coverageAreaRepository = coverageAreaRepository;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
        }

        // Register

        [AllowAnonymous]
        public IActionResult Register()
        {
            return View(new TechnicianMultiStepRegisterVM());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(TechnicianMultiStepRegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" \\n ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(errors);
            }

            var user = new ApplicationUser
            {
                UserName = vm.TechnicianEmail,
                Email = vm.TechnicianEmail,
                FirstName = vm.TechnicianName,
                LastName = "Technician",
                City = vm.City,
                EmailConfirmed = true,
                UserRole = "Technician"
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Technician");

            var technician = new Maintra.Models.Technician
            {
                Name = vm.TechnicianName,
                ContactEmail = vm.TechnicianEmail,
                ContactPhone = vm.TechnicianPhone,
                CreatedAt = DateTime.UtcNow,
                Status = true,
                ApplicationUserId = user.Id
            };

            await _TechnicianRepository.AddAsync(technician);
            await _TechnicianRepository.CommitAsync();

            user.TechnicianId = technician.Id;
            await _userManager.UpdateAsync(user);


            if (vm.SelectedServiceIds != null && vm.SelectedServiceIds.Any())
            {
                foreach (var serviceId in vm.SelectedServiceIds)
                {
                    var technicianService = new TechnicianService
                    {
                        TechnicianId = technician.Id,
                        ServiceId = serviceId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _TechnicianServiceRepository.AddAsync(technicianService);
                }
                await _TechnicianServiceRepository.CommitAsync();
            }

            return RedirectToAction("Login");
        }

        // Login 
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByNameAsync(vm.UserNameOREmail) ?? await _userManager.FindByEmailAsync(vm.UserNameOREmail);
            if (user is null || user.TechnicianId == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Technician credentials");
                return View(vm);
            }

            var result = await _signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                    ModelState.AddModelError(string.Empty, "Too many attempts, try again later");
                else if (!user.EmailConfirmed)
                    ModelState.AddModelError(string.Empty, "Please confirm your email first");
                else
                    ModelState.AddModelError(string.Empty, "Invalid credentials");

                return View(vm);
            }

            return RedirectToAction("Dashboard", new { id = user.TechnicianId });
        }


        // Confirm Email 
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                TempData["error-notification"] = "Invalid user credentials.";
                return RedirectToAction("Login");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                TempData["error-notification"] = "Invalid or expired token.";
            else
                TempData["success-notification"] = "Email confirmed successfully!";

            return RedirectToAction("Login");
        }

        // Forget Password 
        [AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByNameAsync(vm.UserNameOREmail) ?? await _userManager.FindByEmailAsync(vm.UserNameOREmail);
            if (user is null || user.TechnicianId == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Technician credentials");
                return View(vm);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(ResetPassword), "Technician", new { area = "Identity", token, userId = user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email!, "Reset Technician Password",
                $"<h1>Reset your password by clicking <a href='{link}'>here</a></h1>");

            TempData["success-notification"] = "Password reset link sent successfully!";
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult ResetPassword(string userId, string token)
        {
            return View(new ResetPasswordVM { ApplicationUserId = userId, Token = token });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM vm)
        {
            var user = await _userManager.FindByIdAsync(vm.ApplicationUserId);
            if (user is null) return NotFound();

            var result = await _userManager.ResetPasswordAsync(user, vm.Token, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(vm);
            }

            TempData["success-notification"] = "Password reset successfully!";
            return RedirectToAction("Login");
        }

        // Dashboard 
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> Dashboard(int id)
        {
            var Technician = await _TechnicianRepository.GetOneAsync(c => c.Id == id, includes: new Expression<Func<Maintra.Models.Technician, object>>[] { c => c.TechnicianProfile });
            if (Technician == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.TechnicianId != Technician.Id && !User.IsInRole("Admin"))
                return Forbid();

            return View(Technician);
        }

        // EditTechnician 
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var technician = await _TechnicianRepository.GetOneAsync(c => c.Id == id);
            if (technician == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.TechnicianId != technician.Id && !User.IsInRole("Admin"))
                return Forbid();

            var vm = new TechnicianEditVM
            {
                Id = technician.Id,
                Name = technician.Name,
                Description = technician.Description,
                ContactEmail = technician.ContactEmail,
                ContactPhone = technician.ContactPhone,
                Website = technician.Website,
                Status = technician.Status,
                Logo = technician.Logo,
                Docs = technician.Docs,
                Rating = technician.Rating
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> Edit(TechnicianEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var technician = await _TechnicianRepository.GetOneAsync(c => c.Id == vm.Id);
            if (technician == null) return NotFound();

            // Logo Upload
            if (vm.LogoFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/technicians/logos");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + "_" + vm.LogoFile.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.LogoFile.CopyToAsync(fileStream);
                }

                vm.Logo = "/uploads/technicians/logos/" + fileName;
            }

            // Docs Upload
            if (vm.DocsFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/technicians/docs");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + "_" + vm.DocsFile.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.DocsFile.CopyToAsync(fileStream);
                }

                vm.Docs = "/uploads/technicians/docs/" + fileName;
            }

            technician.Name = vm.Name;
            technician.Description = vm.Description;
            technician.ContactEmail = vm.ContactEmail;
            technician.ContactPhone = vm.ContactPhone;
            technician.Website = vm.Website;
            technician.Status = vm.Status;
            technician.Logo = vm.Logo ?? technician.Logo;
            technician.Docs = vm.Docs ?? technician.Docs;

            _TechnicianRepository.Update(technician);
            await _TechnicianRepository.CommitAsync();

            TempData["success-notification"] = "Technician updated successfully!";
            return RedirectToAction("Dashboard", new { id = technician.Id });
        }

        // PROVIDER PROFILE 

        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> Profile(int id)
        {
            var technician = await _TechnicianRepository.GetOneAsync(
                c => c.Id == id,
                includes: new Expression<Func<Maintra.Models.Technician, object>>[] { c => c.TechnicianProfile });

            if (technician == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.TechnicianId != technician.Id && !User.IsInRole("Admin"))
                return Forbid();

            if (technician.TechnicianProfile == null)
            {
                technician.TechnicianProfile = new TechnicianProfile
                {
                    TechnicianId = technician.Id,
                    CreatedAt = DateTime.UtcNow
                };
                await _TechnicianProfileRepository.AddAsync(technician.TechnicianProfile);
                await _TechnicianProfileRepository.CommitAsync();
            }

            return View(technician.TechnicianProfile);
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> UpdateProfile(TechnicianProfile model)
        {
            var profile = await _TechnicianProfileRepository.GetOneAsync(p => p.Id == model.Id);
            if (profile == null) return NotFound();

            profile.About = model.About;
            profile.WorkingHours = model.WorkingHours;
            profile.UpdatedAt = DateTime.UtcNow;

            _TechnicianProfileRepository.Update(profile);
            await _TechnicianProfileRepository.CommitAsync();

            TempData["success-notification"] = "Profile updated successfully!";
            return RedirectToAction("Dashboard", new { id = profile.TechnicianId });
        }




        // SERVICES (Redirect to Area Technician) 

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult Services(int TechnicianId)
        {
            return RedirectToAction("Index", "TechnicianService", new { area = "Technician" });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult AddService(int TechnicianId)
        {
            return RedirectToAction("Create", "TechnicianService", new { area = "Technician" });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult EditService(int id)
        {
            return RedirectToAction("Edit", "TechnicianService", new { area = "Technician", id });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult DeleteService(int id)
        {
            return RedirectToAction("Delete", "TechnicianService", new { area = "Technician", id });
        }

        // COVERAGE AREAS (Redirect to Area Technician)

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult CoverageAreas(int TechnicianId)
        {
            return RedirectToAction("Index", "TechnicianCoverageArea", new { area = "Technician" });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult AddCoverageArea(int TechnicianId)
        {
            return RedirectToAction("Create", "TechnicianCoverageArea", new { area = "Technician" });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult EditCoverageArea(int id)
        {
            return RedirectToAction("Edit", "TechnicianCoverageArea", new { area = "Technician", id });
        }

        [Authorize(Roles = "Technician,Admin")]
        public IActionResult DeleteCoverageArea(int id)
        {
            return RedirectToAction("Delete", "TechnicianCoverageArea", new { area = "Technician", id });
        }

        // GALLERY 

        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> Gallery(int TechnicianId)
        {
            var technician = await _TechnicianRepository.GetOneAsync(c => c.Id == TechnicianId);
            if (technician == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.TechnicianId != technician.Id && !User.IsInRole("Admin"))
                return Forbid();

            var gallery = await _TechnicianGalleryRepository.GetAsync(g => g.TechnicianId == TechnicianId);

            ViewBag.TechnicianId = TechnicianId;
            ViewBag.TechnicianName = technician.Name;

            return View(gallery);
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> UploadGalleryImage(int TechnicianId, IFormFile imageFile, string description)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["error-notification"] = "Please select an image";
                return RedirectToAction("Gallery", new { TechnicianId });
            }

            // Veryfing file extention
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["error-notification"] = "Only image files (jpg, jpeg, png, gif, webp) are allowed";
                return RedirectToAction("Gallery", new { TechnicianId });
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/technicians/gallery");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            var galleryImage = new TechnicianGallery
            {
                TechnicianId = TechnicianId,
                ImageUrl = "/uploads/technicians/gallery/" + fileName,
                Description = description,
                UploadedAt = DateTime.UtcNow
            };

            await _TechnicianGalleryRepository.AddAsync(galleryImage);
            await _TechnicianGalleryRepository.CommitAsync();

            TempData["success-notification"] = "Image uploaded successfully!";
            return RedirectToAction("Gallery", new { TechnicianId });
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> DeleteGalleryImage(int id)
        {
            var image = await _TechnicianGalleryRepository.GetOneAsync(g => g.Id == id);
            if (image == null) return NotFound();

            int technicianId = image.TechnicianId;

            // Delete file from disk
            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, image.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _TechnicianGalleryRepository.Delete(image);
            await _TechnicianGalleryRepository.CommitAsync();

            TempData["success-notification"] = "Image deleted successfully!";
            return RedirectToAction("Gallery", new { TechnicianId = technicianId });
        }

        // SOCIAL LINKS

        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> SocialLinks(int TechnicianId)
        {
            var technician = await _TechnicianRepository.GetOneAsync(c => c.Id == TechnicianId);
            if (technician == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.TechnicianId != technician.Id && !User.IsInRole("Admin"))
                return Forbid();

            var socialLinks = await _TechnicianSocialLinkRepository.GetAsync(sl => sl.TechnicianId == TechnicianId);

            ViewBag.TechnicianId = TechnicianId;
            ViewBag.TechnicianName = technician.Name;

            return View(socialLinks);
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> AddSocialLink(int TechnicianId, string platformName, string profileUrl, string iconUrl)
        {
            if (string.IsNullOrEmpty(platformName) || string.IsNullOrEmpty(profileUrl))
            {
                TempData["error-notification"] = "Platform name and profile URL are required";
                return RedirectToAction("SocialLinks", new { TechnicianId });
            }

            var socialLink = new TechnicianSocialLink
            {
                TechnicianId = TechnicianId,
                PlatformName = platformName,
                ProfileUrl = profileUrl,
                IconUrl = iconUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _TechnicianSocialLinkRepository.AddAsync(socialLink);
            await _TechnicianSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = "Social link added successfully!";
            return RedirectToAction("SocialLinks", new { TechnicianId });
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> ToggleSocialLink(int id)
        {
            var socialLink = await _TechnicianSocialLinkRepository.GetOneAsync(sl => sl.Id == id);
            if (socialLink == null) return NotFound();

            socialLink.IsActive = !socialLink.IsActive;
            socialLink.UpdatedAt = DateTime.UtcNow;

            _TechnicianSocialLinkRepository.Update(socialLink);
            await _TechnicianSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = $"Social link {(socialLink.IsActive ? "activated" : "deactivated")} successfully!";
            return RedirectToAction("SocialLinks", new { TechnicianId = socialLink.TechnicianId });
        }

        [HttpPost]
        [Authorize(Roles = "Technician,Admin")]
        public async Task<IActionResult> DeleteSocialLink(int id)
        {
            var socialLink = await _TechnicianSocialLinkRepository.GetOneAsync(sl => sl.Id == id);
            if (socialLink == null) return NotFound();

            int technicianId = socialLink.TechnicianId;

            _TechnicianSocialLinkRepository.Delete(socialLink);
            await _TechnicianSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = "Social link deleted successfully!";
            return RedirectToAction("SocialLinks", new { TechnicianId = technicianId });
        }

        // ACCESS DENIED

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}



