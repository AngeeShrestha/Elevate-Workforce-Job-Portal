namespace JobPortal.Models
{
    public class DashboardViewModel
    {
        // ── User context ──────────────────────────────
        public string UserType { get; set; }   // "Admin", "Company", "Candidate"
        public string UserEmail { get; set; }
        public string CompanyName { get; set; }

        // ── Admin stats ───────────────────────────────
        public int OrganizationCount { get; set; }
        public int VendorCount { get; set; }
        public int CategoryCount { get; set; }
        public int JobListingCount { get; set; }
        public int TotalApplicationCount { get; set; }

        // ── Company stats ─────────────────────────────
        public int MyJobsCount { get; set; }
        public int MyApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public int ShortlistedCount { get; set; }
        public List<CompanyJobSummary> MyRecentJobs { get; set; }
        public List<RecentApplicationSummary> MyRecentApplications { get; set; }

        // ── Candidate stats ───────────────────────────
        public int AppliedJobsCount { get; set; }
        public int PendingCount { get; set; }
        public int ReviewedCount { get; set; }
        public int ShortlistedByCompanyCount { get; set; }
        public List<CandidateApplicationSummary> MyApplications { get; set; }

        public DashboardViewModel()
        {
            MyRecentJobs = new List<CompanyJobSummary>();
            MyRecentApplications = new List<RecentApplicationSummary>();
            MyApplications = new List<CandidateApplicationSummary>();
        }
    }

    // Helper classes for table rows
    public class CompanyJobSummary
    {
        public int JobDescriptionId { get; set; }
        public string Position { get; set; }
        public string CategoryName { get; set; }
        public DateTime? EndDate { get; set; }
        public int ApplicationCount { get; set; }
    }

    public class RecentApplicationSummary
    {
        public int JobApplicationId { get; set; }
        public string Position { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantEmail { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Status { get; set; }
    }

    public class CandidateApplicationSummary
    {
        public int JobApplicationId { get; set; }
        public string Position { get; set; }
        public string VendorName { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Status { get; set; }
    }
}