namespace CAPA.Models
{

    // Action.cs (Entity)
    public class Action
    {
        public int Id { get; set; }
        public int NonConformityId { get; set; } // FK to NonConformity
        public ActionType Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string AssignedToId { get; set; } // FK to AspNetUsers (the person responsible)
        public ActionStatus Status { get; set; } = ActionStatus.Open;

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }

        // Navigation Properties
        public NonConformity NonConformity { get; set; }
        public ApplicationUser AssignedTo { get; set; }
        public ICollection<ActionAttachment> Attachments { get; set; }
        public ICollection<ActionComment> Comments { get; set; }
    }
}
