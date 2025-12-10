namespace CAPA.Models
{
    public class WorkflowStep
    {
        public int Id { get; set; }

        // --- Transition Definition ---

        // The current status of the NonConformity (e.g., Investigation)
        public NonConformityStatus FromStatus { get; set; }

        // The status the NonConformity will move to (e.g., ActionPlanning)
        public NonConformityStatus ToStatus { get; set; }

        // --- Approval & Task Requirements ---

        // Does this transition require explicit approval (e.g., by a QA Manager)?
        public bool RequiresApproval { get; set; }

        // If approval is required, which role must perform the approval? (FK to AspNetRoles)
        public string RequiredRole { get; set; }

        // Optional: Indicates if a specific technical artifact must be attached/completed 
        // before this transition is allowed (e.g., RCAEntry must exist).
        public ArtifactRequirement RequiredArtifact { get; set; } = ArtifactRequirement.None;

        // Optional: If True, indicates this step can be auto-advanced (e.g., when all Actions are Verified)
        public bool IsAutomatedTransition { get; set; }

        // Description for display in the Admin/Workflow Designer UI
        public string Description { get; set; }
    }
}
