using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class JobDescriptionViewModel
    {
        public int JobDescriptionId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Vendor")]
        public int VendorOrgId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Category")]
        public int CategoryId { get; set; }
        public string SubCategory { get; set; }
        public string Position { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Education { get; set; }
        public string Level { get; set; }
        public string NoOfVacancy { get; set; }
        public string Description { get; set; }
        public int Experience { get; set; }
        public string Salary { get; set; }
        public string VendorName { get; set; }
        public string CategoryName { get; set; }
        public List<JobDescriptionViewModel> JobDescriptionList { get; set; }
        public IEnumerable<SelectListItem> VendorList { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 6;
        public int TotalCount { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public JobDescriptionViewModel()
        {
            JobDescriptionList = new List<JobDescriptionViewModel>();
        }
    }
}