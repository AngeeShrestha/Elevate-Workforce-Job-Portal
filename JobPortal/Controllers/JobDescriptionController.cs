using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobPortal.Controllers
{
    [Authorize]
    public class JobDescriptionController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly UserManager<ApplicationIdentityUser> _userManager;

        public JobDescriptionController(
            ApplicationDbContext applicationDbContext,
            UserManager<ApplicationIdentityUser> userManager)
        {
            _applicationDbContext = applicationDbContext;
            _userManager = userManager;
        }

        // Helper: get the VendorId of the currently logged-in user
        private int? GetCurrentUserVendorId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _applicationDbContext.Users
                .Where(x => x.Id == userId)
                .FirstOrDefault() as ApplicationIdentityUser;
            return user?.OrgId;
        }

        public IActionResult Index()
        {
            var currentVendorId = GetCurrentUserVendorId();

            JobDescriptionViewModel model = new JobDescriptionViewModel();
            var query = from o in _applicationDbContext.JobDescription
                        join j in _applicationDbContext.Category
                            on o.CategoryId equals j.CategoryId into categoryGroup
                        from j in categoryGroup.DefaultIfEmpty()
                        join k in _applicationDbContext.Vendor
                            on o.VendorOrgId equals k.VendorId into vendorGroup
                        from k in vendorGroup.DefaultIfEmpty()
                        where o.DeletedDate == null
                        select new JobDescriptionViewModel
                        {
                            JobDescriptionId = o.JobDescriptionId,
                            VendorOrgId = o.VendorOrgId,
                            CategoryId = o.CategoryId,
                            SubCategory = o.SubCategory,
                            Position = o.Position,
                            StartDate = o.StartDate,
                            EndDate = o.EndDate,
                            Education = o.Education,
                            Level = o.Level,
                            NoOfVacancy = o.NoOfVacancy,
                            Description = o.Description,
                            Experience = o.Experience,
                            Salary = o.Salary,
                            VendorName = k != null ? k.VendorName : "No Vendor",
                            CategoryName = j != null ? j.CategoryName : "No Category"
                        };

            // If user belongs to a company, only show their jobs
            if (currentVendorId.HasValue)
                query = query.Where(x => x.VendorOrgId == currentVendorId.Value);

            model.JobDescriptionList = query.ToList();
            return View(model);
        }

        public IActionResult Create()
        {
            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.VendorList = Utility.CommonUtilities.GetVendorList(_applicationDbContext);
            model.CategoryList = Utility.CommonUtilities.GetCategoryList(_applicationDbContext);

            // Pre-select the vendor for the logged-in company user
            var currentVendorId = GetCurrentUserVendorId();
            if (currentVendorId.HasValue)
                model.VendorOrgId = currentVendorId.Value;

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(JobDescriptionViewModel model)
        {
            var currentVendorId = GetCurrentUserVendorId();

            JobDescription entity = new JobDescription();
            entity.JobDescriptionId = model.JobDescriptionId;
            // If user belongs to a company, force their VendorId regardless of form value
            entity.VendorOrgId = currentVendorId ?? model.VendorOrgId;
            entity.CategoryId = model.CategoryId;
            entity.SubCategory = model.SubCategory;
            entity.Position = model.Position;
            entity.StartDate = model.StartDate;
            entity.EndDate = model.EndDate;
            entity.Education = model.Education;
            entity.Level = model.Level;
            entity.NoOfVacancy = model.NoOfVacancy;
            entity.Description = model.Description;
            entity.Experience = model.Experience;
            entity.Salary = model.Salary;
            entity.CreatedDate = DateTime.Now;
            entity.CreatedBy = 1;

            _applicationDbContext.Entry(entity).State = EntityState.Added;
            _applicationDbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var currentVendorId = GetCurrentUserVendorId();
            var data = _applicationDbContext.JobDescription
                .Where(x => x.JobDescriptionId == id).FirstOrDefault();

            if (data == null) return NotFound();

            // Block if this job doesn't belong to the logged-in company
            if (currentVendorId.HasValue && data.VendorOrgId != currentVendorId.Value)
                return Forbid();

            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.JobDescriptionId = data.JobDescriptionId;
            model.VendorOrgId = data.VendorOrgId;
            model.CategoryId = data.CategoryId;
            model.SubCategory = data.SubCategory;
            model.Position = data.Position;
            model.StartDate = data.StartDate;
            model.EndDate = data.EndDate;
            model.Education = data.Education;
            model.Level = data.Level;
            model.NoOfVacancy = data.NoOfVacancy;
            model.Description = data.Description;
            model.Experience = data.Experience;
            model.Salary = data.Salary;
            model.VendorList = Utility.CommonUtilities.GetVendorList(_applicationDbContext);
            model.CategoryList = Utility.CommonUtilities.GetCategoryList(_applicationDbContext);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(JobDescriptionViewModel model)
        {
            var currentVendorId = GetCurrentUserVendorId();
            var existing = _applicationDbContext.JobDescription
                .Where(x => x.JobDescriptionId == model.JobDescriptionId).FirstOrDefault();

            if (existing == null) return NotFound();

            // Block if this job doesn't belong to the logged-in company
            if (currentVendorId.HasValue && existing.VendorOrgId != currentVendorId.Value)
                return Forbid();

            JobDescription entity = new JobDescription();
            entity.JobDescriptionId = model.JobDescriptionId;
            entity.VendorOrgId = existing.VendorOrgId; // keep original vendor
            entity.CategoryId = model.CategoryId;
            entity.SubCategory = model.SubCategory;
            entity.Position = model.Position;
            entity.StartDate = model.StartDate;
            entity.EndDate = model.EndDate;
            entity.Education = model.Education;
            entity.Level = model.Level;
            entity.NoOfVacancy = model.NoOfVacancy;
            entity.Description = model.Description;
            entity.Experience = model.Experience;
            entity.Salary = model.Salary;
            entity.UpdatedBy = 1;
            entity.UpdatedDate = DateTime.Now;

            _applicationDbContext.Entry(entity).State = EntityState.Modified;
            _applicationDbContext.Entry(entity).Property(x => x.CreatedBy).IsModified = false;
            _applicationDbContext.Entry(entity).Property(x => x.CreatedDate).IsModified = false;
            _applicationDbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var currentVendorId = GetCurrentUserVendorId();
            var data = _applicationDbContext.JobDescription
                .Where(x => x.JobDescriptionId == id).FirstOrDefault();

            if (data == null) return NotFound();

            // Block if this job doesn't belong to the logged-in company
            if (currentVendorId.HasValue && data.VendorOrgId != currentVendorId.Value)
                return Forbid();

            data.DeletedBy = 1;
            data.DeletedDate = DateTime.Now;
            _applicationDbContext.Entry(data).State = EntityState.Modified;
            _applicationDbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}