namespace CAPA.Models
{

    // NonConformity.cs (Entity)
    public class NonConformity
    {
        public int Id { get; set; }
        public string NCRNumber { get; set; } // Unique, e.g., NCR-2025-0001
        public string Title { get; set; }
        public string Description { get; set; }

        public NonConformityStatus Status { get; set; } = NonConformityStatus.New;
        public Severity Severity { get; set; }

        // Foreign Keys
        public string ReporterId { get; set; } // FK to AspNetUsers
        public int DepartmentId { get; set; }  // FK to Department

        // Dates
        public DateTime DiscoveryDate { get; set; }
        public DateTime DueDate { get; set; } // Target closure date based on Severity rule

        // Audit Fields (using IAuditEntity interface)
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public Department Department { get; set; }
        public ICollection<NonConformityAttachment> Attachments { get; set; } = new List<NonConformityAttachment>();
        public ICollection<Action> Actions { get; set; } = new List<Action>();
        public ICollection<WorkflowHistory> WorkflowHistory { get; set; } = new List<WorkflowHistory>();
    }
}
