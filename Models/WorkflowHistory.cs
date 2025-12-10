namespace CAPA.Models
{
    // WorkflowHistory.cs
    public class WorkflowHistory
    {
        public int Id { get; set; }
        public int NonConformityId { get; set; }
        public NonConformityStatus FromStatus { get; set; }
        public NonConformityStatus ToStatus { get; set; }
        public string ActorId { get; set; } // User who initiated the change
        public DateTime Timestamp { get; set; }
        public string Note { get; set; } // Justification/Comments for the change

        public NonConformity NonConformity { get; set; }
        // Navigation to Actor (ApplicationUser)
    }
}
