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
    public class ProviderController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRepository<Maintra.Models.Provider> _ProviderRepository;
        private readonly IRepository<ProviderProfile> _ProviderProfileRepository;
        private readonly IRepository<ProviderGallery> _ProviderGalleryRepository;
        private readonly IRepository<ProviderSocialLink> _ProviderSocialLinkRepository;
        private readonly IRepository<ProviderService> _ProviderServiceRepository;
        private readonly IRepository<ProviderCoverageArea> _ProviderCoverageAreaRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<CoverageArea> _coverageAreaRepository;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProviderController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IRepository<Maintra.Models.Provider> ProviderRepository,
            IRepository<ProviderProfile> ProviderProfileRepository,
            IRepository<ProviderService> ProviderServiceRepository,
            IRepository<ProviderGallery> ProviderGalleryRepository,
            IRepository<ProviderSocialLink> ProviderSocialLinkRepository,
            IRepository<ProviderCoverageArea> ProviderCoverageAreaRepository,
            IRepository<Service> serviceRepository,
            IRepository<CoverageArea> coverageAreaRepository,
            IWebHostEnvironment webHostEnvironment,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _ProviderRepository = ProviderRepository;
            _ProviderProfileRepository = ProviderProfileRepository;
            _ProviderServiceRepository = ProviderServiceRepository;
            _ProviderGalleryRepository = ProviderGalleryRepository;
            _ProviderSocialLinkRepository = ProviderSocialLinkRepository;
            _ProviderCoverageAreaRepository = ProviderCoverageAreaRepository;
            _serviceRepository = serviceRepository;
            _coverageAreaRepository = coverageAreaRepository;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            var vm = new ProviderMultiStepRegisterVM();

            var coverageAreas = await _coverageAreaRepository.GetAsync();
            ViewBag.CoverageAreas = coverageAreas;

            System.Diagnostics.Debug.WriteLine($"=== Coverage Areas Debug ===");
            System.Diagnostics.Debug.WriteLine($"Total areas found: {coverageAreas?.Count() ?? 0}");

            if (coverageAreas != null && coverageAreas.Any())
            {
                foreach (var area in coverageAreas)
                {
                    System.Diagnostics.Debug.WriteLine($"Area: Id={area.Id}, Name={area.Name}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("WARNING: No coverage areas found in database!");
            }

            return View(vm);
        }
       
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(ProviderMultiStepRegisterVM vm, string OtherServiceCustomName = null)
        {
            bool isOtherSelected = vm.SelectedServiceIds != null && vm.SelectedServiceIds.Contains(99);

            if (ModelState.ContainsKey("OtherServiceName"))
            {
                ModelState["OtherServiceName"].Errors.Clear();
                ModelState["OtherServiceName"].ValidationState = Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid;
            }

            if (!isOtherSelected)
            {
                OtherServiceCustomName = null;
            }


            if (!ModelState.IsValid)
            {
                var errors = string.Join(" \\n ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(errors);
            }

            var user = new ApplicationUser
            {
                UserName = vm.ProviderEmail,
                Email = vm.ProviderEmail,
                FirstName = vm.ProviderName,
                LastName = vm.ProviderName,
                City = vm.City,
                EmailConfirmed = true,
                UserRole = "Provider"
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Provider");

            var provider = new Maintra.Models.Provider
            {
                Name = vm.ProviderName,
                ContactEmail = vm.ProviderEmail,
                ContactPhone = vm.ProviderPhone,
                CreatedAt = DateTime.UtcNow,
                Status = true,
                ApplicationUserId = user.Id
            };

            await _ProviderRepository.AddAsync(provider);
            await _ProviderRepository.CommitAsync();

            user.ProviderId = provider.Id;
            await _userManager.UpdateAsync(user);

            List<int> finalServiceIds = new List<int>();

            if (vm.SelectedServiceIds != null && vm.SelectedServiceIds.Any())
            {
                foreach (var serviceId in vm.SelectedServiceIds)
                {
                    if (serviceId == 99 && !string.IsNullOrEmpty(OtherServiceCustomName))
                    {
                        var customService = new Service
                        {
                            Name = OtherServiceCustomName,
                            Description = "Custom service added by provider",
                            Status = true,
                           
                        };
                        await _serviceRepository.AddAsync(customService);
                        await _serviceRepository.CommitAsync();

                        finalServiceIds.Add(customService.Id);
                    }
                    else if (serviceId != 99) 
                    {
                        finalServiceIds.Add(serviceId);
                    }
                }

                // حفظ الخدمات في ProviderService
                foreach (var serviceId in finalServiceIds)
                {
                    var providerService = new ProviderService
                    {
                        ProviderId = provider.Id,
                        ServiceId = serviceId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _ProviderServiceRepository.AddAsync(providerService);
                }
                await _ProviderServiceRepository.CommitAsync();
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
            if (!ModelState.IsValid)
                
                return View(vm);

            var user = await _userManager.FindByNameAsync(vm.UserNameOREmail) ?? await _userManager.FindByEmailAsync(vm.UserNameOREmail);
            if (user is null || user.ProviderId == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Provider credentials");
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

            return RedirectToAction("Dashboard", new { id = user.ProviderId });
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
            if (user is null || user.ProviderId == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Provider credentials");
                return View(vm);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(ResetPassword), "Provider", new { area = "Identity", token, userId = user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email!, "Reset Provider Password",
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
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> Dashboard(int id)
        {
            var Provider = await _ProviderRepository.GetOneAsync(c => c.Id == id,
                includes: new Expression<Func<Maintra.Models.Provider, object>>[] { c => c.ProviderProfile });
            if (Provider == null)
                
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.ProviderId != Provider.Id && !User.IsInRole("Admin"))
                return Forbid();

            return View(Provider);
        }

        // EditProvider 

        [HttpGet]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var provider = await _ProviderRepository.GetOneAsync(c => c.Id == id);
            if (provider == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.ProviderId != provider.Id && !User.IsInRole("Admin"))
                return Forbid();

            var vm = new ProviderEditVM
            {
                Id = provider.Id,
                Name = provider.Name,
                Description = provider.Description,
                ContactEmail = provider.ContactEmail,
                ContactPhone = provider.ContactPhone,
                Website = provider.Website,
                Status = provider.Status,
                Logo = provider.Logo,
                Docs = provider.Docs,
                Rating = provider.Rating
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> Edit(ProviderEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var provider = await _ProviderRepository.GetOneAsync(c => c.Id == vm.Id);
            if (provider == null) return NotFound();

            // Logo Upload
            if (vm.LogoFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/providers/logos");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + "_" + vm.LogoFile.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.LogoFile.CopyToAsync(fileStream);
                }

                vm.Logo = "/uploads/providers/logos/" + fileName;
            }

            // Docs Upload
            if (vm.DocsFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/providers/docs");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + "_" + vm.DocsFile.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.DocsFile.CopyToAsync(fileStream);
                }

                vm.Docs = "/uploads/providers/docs/" + fileName;
            }

            provider.Name = vm.Name;
            provider.Description = vm.Description;
            provider.ContactEmail = vm.ContactEmail;
            provider.ContactPhone = vm.ContactPhone;
            provider.Website = vm.Website;
            provider.Status = vm.Status;
            provider.Logo = vm.Logo ?? provider.Logo;
            provider.Docs = vm.Docs ?? provider.Docs;

            _ProviderRepository.Update(provider);
            await _ProviderRepository.CommitAsync();

            TempData["success-notification"] = "Provider updated successfully!";
            return RedirectToAction("Dashboard", new { id = provider.Id });
        }

        // PROVIDER PROFILE 

        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> Profile(int id)
        {
            var provider = await _ProviderRepository.GetOneAsync(
                c => c.Id == id,
                includes: new Expression<Func<Maintra.Models.Provider, object>>[] { c => c.ProviderProfile });

            if (provider == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.ProviderId != provider.Id && !User.IsInRole("Admin"))
                return Forbid();

            if (provider.ProviderProfile == null)
            {
                provider.ProviderProfile = new ProviderProfile
                {
                    ProviderId = provider.Id,
                    CreatedAt = DateTime.UtcNow
                };
                await _ProviderProfileRepository.AddAsync(provider.ProviderProfile);
                await _ProviderProfileRepository.CommitAsync();
            }

            return View(provider.ProviderProfile);
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> UpdateProfile(ProviderProfile model)
        {
            var profile = await _ProviderProfileRepository.GetOneAsync(p => p.Id == model.Id);
            if (profile == null) return NotFound();

            profile.About = model.About;
            profile.WorkingHours = model.WorkingHours;
            profile.UpdatedAt = DateTime.UtcNow;

            _ProviderProfileRepository.Update(profile);
            await _ProviderProfileRepository.CommitAsync();

            TempData["success-notification"] = "Profile updated successfully!";
            return RedirectToAction("Dashboard", new { id = profile.ProviderId });
        }




        // SERVICES (Redirect to Area Provider) 

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult Services(int ProviderId)
        {
            return RedirectToAction("Index", "ProviderService", new { area = "Provider" });
        }

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult AddService(int ProviderId)
        {
            return RedirectToAction("Create", "ProviderService", new { area = "Provider" });
        }

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult EditService(int id)
        {
            return RedirectToAction("Edit", "ProviderService", new { area = "Provider", id });
        }
        
        [Authorize(Roles = "Provider,Admin")]
        public IActionResult DeleteService(int id)
        {
            return RedirectToAction("Delete", "ProviderService", new { area = "Provider", id });
        }

        // COVERAGE AREAS (Redirect to Area Provider)

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult CoverageAreas(int ProviderId)
        {
            return RedirectToAction("Index", "ProviderCoverageArea", new { area = "Provider" });
        }

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult AddCoverageArea(int ProviderId)
        {
            return RedirectToAction("Create", "ProviderCoverageArea", new { area = "Provider" });
        }

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult EditCoverageArea(int id)
        {
            return RedirectToAction("Edit", "ProviderCoverageArea", new { area = "Provider", id });
        }

        [Authorize(Roles = "Provider,Admin")]
        public IActionResult DeleteCoverageArea(int id)
        {
            return RedirectToAction("Delete", "ProviderCoverageArea", new { area = "Provider", id });
        }

        // GALLERY 

        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> Gallery(int ProviderId)
        {
            var provider = await _ProviderRepository.GetOneAsync(c => c.Id == ProviderId);
            if (provider == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.ProviderId != provider.Id && !User.IsInRole("Admin"))
                return Forbid();

            var gallery = await _ProviderGalleryRepository.GetAsync
                (g => g.ProviderId == ProviderId);

            ViewBag.ProviderId = ProviderId;
            ViewBag.ProviderName = provider.Name;

            return View(gallery);
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> UploadGalleryImage(int ProviderId, IFormFile imageFile, string description)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["error-notification"] = "Please select an image";
                return RedirectToAction("Gallery", new { ProviderId });
            }

            // Veryfing file extention
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["error-notification"] = "Only image files (jpg, jpeg, png, gif, webp) are allowed";
                return RedirectToAction("Gallery", new { ProviderId });
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/providers/gallery");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            var galleryImage = new ProviderGallery
            {
                ProviderId = ProviderId,
                ImageUrl = "/uploads/providers/gallery/" + fileName,
                Description = description,
                UploadedAt = DateTime.UtcNow
            };

            await _ProviderGalleryRepository.AddAsync(galleryImage);
            await _ProviderGalleryRepository.CommitAsync();

            TempData["success-notification"] = "Image uploaded successfully!";
            return RedirectToAction("Gallery", new { ProviderId });
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> DeleteGalleryImage(int id)
        {
            var image = await _ProviderGalleryRepository.GetOneAsync(g => g.Id == id);
            if (image == null) return NotFound();

            int providerId = image.ProviderId;

            // Delete file from disk
            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, image.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _ProviderGalleryRepository.Delete(image);
            await _ProviderGalleryRepository.CommitAsync();

            TempData["success-notification"] = "Image deleted successfully!";
            return RedirectToAction("Gallery", new { ProviderId = providerId });
        }

        // SOCIAL LINKS

        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> SocialLinks(int ProviderId)
        {
            var provider = await _ProviderRepository.GetOneAsync(c => c.Id == ProviderId);
            if (provider == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.ProviderId != provider.Id && !User.IsInRole("Admin"))
                return Forbid();

            var socialLinks = await _ProviderSocialLinkRepository.GetAsync
                (sl => sl.ProviderId == ProviderId);

            ViewBag.ProviderId = ProviderId;
            ViewBag.ProviderName = provider.Name;

            return View(socialLinks);
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> AddSocialLink(int ProviderId, string platformName, string profileUrl, string iconUrl)
        {
            if (string.IsNullOrEmpty(platformName) || string.IsNullOrEmpty(profileUrl))
            {
                TempData["error-notification"] = "Platform name and profile URL are required";
                return RedirectToAction("SocialLinks", new { ProviderId });
            }

            var socialLink = new ProviderSocialLink
            {
                ProviderId = ProviderId,
                PlatformName = platformName,
                ProfileUrl = profileUrl,
                IconUrl = iconUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _ProviderSocialLinkRepository.AddAsync(socialLink);
            await _ProviderSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = "Social link added successfully!";
            return RedirectToAction("SocialLinks", new { ProviderId });
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> ToggleSocialLink(int id)
        {
            var socialLink = await _ProviderSocialLinkRepository.GetOneAsync(sl => sl.Id == id);
            if (socialLink == null) return NotFound();

            socialLink.IsActive = !socialLink.IsActive;
            socialLink.UpdatedAt = DateTime.UtcNow;

            _ProviderSocialLinkRepository.Update(socialLink);
            await _ProviderSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = $"Social link {(socialLink.IsActive ? "activated" : "deactivated")} successfully!";
            return RedirectToAction("SocialLinks", new { ProviderId = socialLink.ProviderId });
        }

        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public async Task<IActionResult> DeleteSocialLink(int id)
        {
            var socialLink = await _ProviderSocialLinkRepository.GetOneAsync(sl => sl.Id == id);
            if (socialLink == null) return NotFound();

            int providerId = socialLink.ProviderId;

            _ProviderSocialLinkRepository.Delete(socialLink);
            await _ProviderSocialLinkRepository.CommitAsync();

            TempData["success-notification"] = "Social link deleted successfully!";
            return RedirectToAction("SocialLinks", new { ProviderId = providerId });
        }

        // ACCESS DENIED

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}


