namespace CAPA.Models
{
    public class ReportFilters
    {
        // --- Basic Filtering ---
        public int? DepartmentId { get; set; }
        public Severity? Severity { get; set; }
        public NonConformityStatus? Status { get; set; }
        public ActionStatus? ActionStatus { get; set; } // To filter by linked action status

        // --- Date Range Filtering ---
        public DateTime? DiscoveryDateStart { get; set; }
        public DateTime? DiscoveryDateEnd { get; set; }
        public DateTime? DueDateStart { get; set; }
        public DateTime? DueDateEnd { get; set; }

        // --- User/Assignment Filtering ---
        public string ReporterUserId { get; set; }
        public string AssignedToUserId { get; set; } // Filter by the user assigned to linked actions

        // --- Keyword Search ---
        public string Keyword { get; set; } // Searches Title or Description
    }
}
