using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobPortal.Controllers
{
    public class JobApplicationController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public JobApplicationController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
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

        // ── PUBLIC: Show application form for a job ──────────────────────────
        [Authorize]
        public IActionResult Apply(int id)
        {
            // Get job details to display on the form
            var job = (from o in _applicationDbContext.JobDescription
                       join j in _applicationDbContext.Category
                           on o.CategoryId equals j.CategoryId into cg
                       from j in cg.DefaultIfEmpty()
                       join k in _applicationDbContext.Vendor
                           on o.VendorOrgId equals k.VendorId into vg
                       from k in vg.DefaultIfEmpty()
                       where o.JobDescriptionId == id && o.DeletedDate == null
                       select new JobApplicationViewModel
                       {
                           JobDescriptionId = o.JobDescriptionId,
                           Position = o.Position,
                           VendorName = k != null ? k.VendorName : "N/A",
                           CategoryName = j != null ? j.CategoryName : "N/A",
                           Salary = o.Salary,
                           Level = o.Level,
                           EndDate = o.EndDate,
                       }).FirstOrDefault();

            if (job == null) return NotFound();

            // Pre-fill email if logged in
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _applicationDbContext.Users.Where(x => x.Id == userId).FirstOrDefault();
            if (user != null) job.ApplicantEmail = user.Email;

            return View(job);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Apply(JobApplicationViewModel model, IFormFile resumeFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Check if user already applied
            var alreadyApplied = _applicationDbContext.JobApplication
                .Any(x => x.JobDescriptionId == model.JobDescriptionId
                        && x.AppliedByUserId == userId
                        && x.DeletedDate == null);

            if (alreadyApplied)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("Apply", new { id = model.JobDescriptionId });
            }

            // Handle resume file upload
            string resumeFileName = null;
            if (resumeFile != null && resumeFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
                Directory.CreateDirectory(uploadsFolder);
                resumeFileName = $"{Guid.NewGuid()}_{resumeFile.FileName}";
                var filePath = Path.Combine(uploadsFolder, resumeFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    resumeFile.CopyTo(stream);
                }
            }

            JobApplication entity = new JobApplication();
            entity.JobDescriptionId = model.JobDescriptionId;
            entity.ApplicantName = model.ApplicantName;
            entity.ApplicantEmail = model.ApplicantEmail;
            entity.ApplicantPhone = model.ApplicantPhone;
            entity.CoverLetter = model.CoverLetter;
            entity.ResumeFileName = resumeFileName;
            entity.AppliedByUserId = userId;
            entity.AppliedDate = DateTime.Now;
            entity.Status = "Pending";
            entity.CreatedDate = DateTime.Now;
            entity.CreatedBy = 1;

            _applicationDbContext.Entry(entity).State = EntityState.Added;
            _applicationDbContext.SaveChanges();

            TempData["Success"] = "Your application has been submitted successfully!";
            return RedirectToAction("Index", "Home");
        }

        // ── COMPANY: View applications for their jobs ─────────────────────────
        [Authorize]
        public IActionResult CompanyApplications()
        {
            var currentVendorId = GetCurrentUserVendorId();
            if (!currentVendorId.HasValue)
                return RedirectToAction("Index", "Home");

            var model = new JobApplicationViewModel();
            model.JobApplicationList = (from a in _applicationDbContext.JobApplication
                                        join j in _applicationDbContext.JobDescription
                                            on a.JobDescriptionId equals j.JobDescriptionId
                                        where j.VendorOrgId == currentVendorId.Value
                                           && a.DeletedDate == null
                                           && j.DeletedDate == null
                                        select new JobApplicationViewModel
                                        {
                                            JobApplicationId = a.JobApplicationId,
                                            JobDescriptionId = a.JobDescriptionId,
                                            Position = j.Position,
                                            ApplicantName = a.ApplicantName,
                                            ApplicantEmail = a.ApplicantEmail,
                                            ApplicantPhone = a.ApplicantPhone,
                                            CoverLetter = a.CoverLetter,
                                            ResumeFileName = a.ResumeFileName,
                                            AppliedDate = a.AppliedDate,
                                            Status = a.Status,
                                        }).ToList();

            return View(model);
        }

        // ── COMPANY: Update application status ───────────────────────────────
        [Authorize]
        public IActionResult UpdateStatus(int id, string status)
        {
            var application = _applicationDbContext.JobApplication
                .Where(x => x.JobApplicationId == id).FirstOrDefault();

            if (application != null)
            {
                application.Status = status;
                application.UpdatedDate = DateTime.Now;
                application.UpdatedBy = 1;
                _applicationDbContext.Entry(application).State = EntityState.Modified;
                _applicationDbContext.SaveChanges();
            }

            return RedirectToAction("CompanyApplications");
        }
    }
}