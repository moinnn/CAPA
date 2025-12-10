namespace CAPA.Models
{
    // ActionStatus.cs (Enum)
    public enum ActionStatus
    {
        Open = 1,
        InProgress = 2,
        Completed = 3,  // User marked it done, awaiting verification
        Verified = 4,   // QA Manager confirmed effectiveness
        Overdue = 99
    }
}
