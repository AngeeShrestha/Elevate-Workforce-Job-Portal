using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobPortal.Controllers
{
    public class CompanyAccountController : Controller
    {
        private readonly UserManager<ApplicationIdentityUser> _userManager;
        private readonly SignInManager<ApplicationIdentityUser> _signInManager;
        private readonly ApplicationDbContext _applicationDbContext;

        public CompanyAccountController(
            UserManager<ApplicationIdentityUser> userManager,
            SignInManager<ApplicationIdentityUser> signInManager,
            ApplicationDbContext applicationDbContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _applicationDbContext = applicationDbContext;
        }

        public IActionResult Register()
        {
            var model = new CompanyRegisterViewModel();
            model.VendorList = GetVendorList();
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Register(CompanyRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();

                // Put errors in TempData so we can see them
                TempData["DebugErrors"] = string.Join(" | ", errors);

                model.VendorList = GetVendorList();
                return View(model);
            }

            var vendor = _applicationDbContext.Vendor
                .Where(x => x.VendorId == model.VendorId && x.DeletedDate == null)
                .FirstOrDefault();

            if (vendor == null)
            {
                ModelState.AddModelError("VendorId", "Selected company not found.");
                model.VendorList = GetVendorList();
                return View(model);
            }

            var vendorAlreadyRegistered = _applicationDbContext.Users
                .OfType<ApplicationIdentityUser>()
                .Any(x => x.OrgId == model.VendorId);

            if (vendorAlreadyRegistered)
            {
                ModelState.AddModelError("VendorId", "This company already has a registered account.");
                model.VendorList = GetVendorList();
                return View(model);
            }

            var user = new ApplicationIdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                OrgId = vendor.VendorId
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // ✅ Assign Company role so dashboard routing works
                await _userManager.AddToRoleAsync(user, "Company");

                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["Success"] = $"Company account created for {vendor.VendorName}. Welcome!";
                return RedirectToAction("Index", "Dashboard", new { area = "" });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.VendorList = GetVendorList();
            return View(model);
        }

        private IEnumerable<SelectListItem> GetVendorList()
        {
            return _applicationDbContext.Vendor
                .Where(x => x.DeletedDate == null)
                .Select(x => new SelectListItem
                {
                    Value = x.VendorId.ToString(),
                    Text = x.VendorName
                }).ToList();
        }
    }
}