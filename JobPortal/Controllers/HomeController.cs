using JobPortal.Data;
using JobPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public HomeController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IActionResult Index(int page = 1)
        {
            const int pageSize = 6;

            var query = from o in _applicationDbContext.JobDescription
                        join j in _applicationDbContext.Category on o.CategoryId equals j.CategoryId into categoryGroup
                        from j in categoryGroup.DefaultIfEmpty()
                        join k in _applicationDbContext.Vendor on o.VendorOrgId equals k.VendorId into vendorGroup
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
                            VendorName = k != null ? k.VendorName : "N/A",
                            CategoryName = j != null ? j.CategoryName : "N/A",
                        };

            int totalCount = query.Count();
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.JobDescriptionList = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            model.CurrentPage = page;
            model.TotalPages = totalPages;
            model.PageSize = pageSize;
            model.TotalCount = totalCount;

            return View(model);
        }

        public IActionResult JobDetails(int id)
        {
            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.JobDescriptionList = (from o in _applicationDbContext.JobDescription
                                        join j in _applicationDbContext.Category on o.CategoryId equals j.CategoryId into categoryGroup
                                        from j in categoryGroup.DefaultIfEmpty()
                                        join k in _applicationDbContext.Vendor on o.VendorOrgId equals k.VendorId into vendorGroup
                                        from k in vendorGroup.DefaultIfEmpty()
                                        where o.DeletedDate == null && o.JobDescriptionId == id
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
                                            VendorName = k != null ? k.VendorName : "N/A",
                                            CategoryName = j != null ? j.CategoryName : "N/A",

                                        }).ToList();

            return View(model);
        }
    }
}