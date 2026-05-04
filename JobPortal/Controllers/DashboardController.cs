using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobPortal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly UserManager<ApplicationIdentityUser> _userManager;

        public DashboardController(
            ApplicationDbContext applicationDbContext,
            UserManager<ApplicationIdentityUser> userManager)
        {
            _applicationDbContext = applicationDbContext;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = _applicationDbContext.Users
                .OfType<ApplicationIdentityUser>()
                .Where(x => x.Id == userId)
                .FirstOrDefault();

            // ✅ Null guard - redirect to login if user not found
            if (user == null)
                return RedirectToAction("Login", "Account", new { area = "Identity" });

            var roles = await _userManager.GetRolesAsync(user);

            var model = new DashboardViewModel();
            model.UserEmail = user.Email;

            // ── COMPANY USER (has OrgId) ──────────────────────────────────────
            if (user.OrgId != null)
            {
                var vendorId = user.OrgId.Value;
                var vendor = _applicationDbContext.Vendor
                    .Where(x => x.VendorId == vendorId)
                    .FirstOrDefault();

                model.UserType = "Company";
                ViewData["UserType"] = model.CompanyName;
                model.CompanyName = vendor?.VendorName ?? "Your Company";

                model.MyJobsCount = _applicationDbContext.JobDescription
                    .Count(x => x.VendorOrgId == vendorId && x.DeletedDate == null);

                model.MyApplicationsCount = (
                    from a in _applicationDbContext.JobApplication
                    join j in _applicationDbContext.JobDescription
                        on a.JobDescriptionId equals j.JobDescriptionId
                    where j.VendorOrgId == vendorId
                       && a.DeletedDate == null
                       && j.DeletedDate == null
                    select a).Count();

                model.PendingApplicationsCount = (
                    from a in _applicationDbContext.JobApplication
                    join j in _applicationDbContext.JobDescription
                        on a.JobDescriptionId equals j.JobDescriptionId
                    where j.VendorOrgId == vendorId
                       && a.Status == "Pending"
                       && a.DeletedDate == null
                       && j.DeletedDate == null
                    select a).Count();

                model.ShortlistedCount = (
                    from a in _applicationDbContext.JobApplication
                    join j in _applicationDbContext.JobDescription
                        on a.JobDescriptionId equals j.JobDescriptionId
                    where j.VendorOrgId == vendorId
                       && a.Status == "Shortlisted"
                       && a.DeletedDate == null
                       && j.DeletedDate == null
                    select a).Count();

                model.MyRecentJobs = (
                    from j in _applicationDbContext.JobDescription
                    join c in _applicationDbContext.Category
                        on j.CategoryId equals c.CategoryId into cg
                    from c in cg.DefaultIfEmpty()
                    where j.VendorOrgId == vendorId && j.DeletedDate == null
                    orderby j.CreatedDate descending
                    select new CompanyJobSummary
                    {
                        JobDescriptionId = j.JobDescriptionId,
                        Position = j.Position,
                        CategoryName = c != null ? c.CategoryName : "N/A",
                        EndDate = j.EndDate,
                        ApplicationCount = _applicationDbContext.JobApplication
                            .Count(a => a.JobDescriptionId == j.JobDescriptionId
                                     && a.DeletedDate == null)
                    }).Take(5).ToList();

                model.MyRecentApplications = (
                    from a in _applicationDbContext.JobApplication
                    join j in _applicationDbContext.JobDescription
                        on a.JobDescriptionId equals j.JobDescriptionId
                    where j.VendorOrgId == vendorId
                       && a.DeletedDate == null
                       && j.DeletedDate == null
                    orderby a.AppliedDate descending
                    select new RecentApplicationSummary
                    {
                        JobApplicationId = a.JobApplicationId,
                        Position = j.Position,
                        ApplicantName = a.ApplicantName,
                        ApplicantEmail = a.ApplicantEmail,
                        AppliedDate = a.AppliedDate,
                        Status = a.Status
                    }).Take(5).ToList();
            }

            // ── ADMIN USER ────────────────────────────────────────────────────
            else if (roles.Contains("Admin") || roles.Contains("SuperAdmin"))
            {
                model.UserType = "Admin";
                ViewData["UserType"] = "Admin";
                model.OrganizationCount = _applicationDbContext.Organization.Count();
                model.VendorCount = _applicationDbContext.Vendor
                    .Count(x => x.DeletedDate == null);
                model.CategoryCount = _applicationDbContext.Category.Count();
                model.JobListingCount = _applicationDbContext.JobDescription
                    .Count(x => x.DeletedDate == null);
                model.TotalApplicationCount = _applicationDbContext.JobApplication
                    .Count(x => x.DeletedDate == null);
            }

            // ── CANDIDATE USER ────────────────────────────────────────────────
            else
            {
                model.UserType = "Candidate";
                ViewData["UserType"] = user?.Email ?? "Candidate";

                model.AppliedJobsCount = _applicationDbContext.JobApplication
                    .Count(x => x.AppliedByUserId == userId && x.DeletedDate == null);

                model.PendingCount = _applicationDbContext.JobApplication
                    .Count(x => x.AppliedByUserId == userId
                              && x.Status == "Pending"
                              && x.DeletedDate == null);

                model.ReviewedCount = _applicationDbContext.JobApplication
                    .Count(x => x.AppliedByUserId == userId
                              && x.Status == "Reviewed"
                              && x.DeletedDate == null);

                model.ShortlistedByCompanyCount = _applicationDbContext.JobApplication
                    .Count(x => x.AppliedByUserId == userId
                              && x.Status == "Shortlisted"
                              && x.DeletedDate == null);

                model.MyApplications = (
                    from a in _applicationDbContext.JobApplication
                    join j in _applicationDbContext.JobDescription
                        on a.JobDescriptionId equals j.JobDescriptionId
                    join k in _applicationDbContext.Vendor
                        on j.VendorOrgId equals k.VendorId into vg
                    from k in vg.DefaultIfEmpty()
                    where a.AppliedByUserId == userId && a.DeletedDate == null
                    orderby a.AppliedDate descending
                    select new CandidateApplicationSummary
                    {
                        JobApplicationId = a.JobApplicationId,
                        Position = j.Position,
                        VendorName = k != null ? k.VendorName : "N/A",
                        AppliedDate = a.AppliedDate,
                        Status = a.Status
                    }).ToList();
            }

            return View(model);
        }
    }
}