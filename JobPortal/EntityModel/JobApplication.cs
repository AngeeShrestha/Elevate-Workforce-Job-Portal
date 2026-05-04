using System.ComponentModel.DataAnnotations;

namespace JobPortal.EntityModel
{
    public class JobApplication : Common
    {
        [Key]
        public int JobApplicationId { get; set; }
        public int JobDescriptionId { get; set; }   // which job
        public string ApplicantName { get; set; }
        public string ApplicantEmail { get; set; }
        public string ApplicantPhone { get; set; }
        public string CoverLetter { get; set; }
        public string ResumeFileName { get; set; }  // uploaded CV filename
        public string AppliedByUserId { get; set; } // IdentityUser Id
        public DateTime AppliedDate { get; set; }
        public string Status { get; set; }          // Pending, Reviewed, Shortlisted, Rejected
    }
}