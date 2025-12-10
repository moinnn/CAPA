namespace CAPA.Models
{
    // ArtifactRequirement.cs (Enum used by WorkflowStep)
    public enum ArtifactRequirement
    {
        None = 0,
        RCAEntry = 1,          // Requires at least one saved RCA (5Whys/Fishbone)
        ContainmentPlan = 2,   // Requires a mandatory attachment/note related to containment
        AllActionsVerified = 3 // Requires all associated Actions to be in Verified status
    }
}
