using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class JobApplicationViewModel
    {
        public int JobApplicationId { get; set; }
        public int JobDescriptionId { get; set; }
        public string Position { get; set; }
        public string VendorName { get; set; }
        public string CategoryName { get; set; }
        public string Salary { get; set; }
        public string Level { get; set; }
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string ApplicantName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string ApplicantEmail { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string ApplicantPhone { get; set; }

        public string CoverLetter { get; set; }
        public string ResumeFileName { get; set; }
        public string AppliedByUserId { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Status { get; set; }

        public List<JobApplicationViewModel> JobApplicationList { get; set; }

        public JobApplicationViewModel()
        {
            JobApplicationList = new List<JobApplicationViewModel>();
        }
    }
}