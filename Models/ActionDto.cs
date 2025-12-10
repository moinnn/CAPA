namespace CAPA.Models
{
    public class ActionDto
    {
        public int Id { get; set; }
        public int NonConformityId { get; set; }
        public string NonConformityNCRNumber { get; set; }

        public ActionType Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string AssignedToName { get; set; } // Full Name of assignee
        public ActionStatus Status { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public int CommentCount { get; set; }
        public int AttachmentCount { get; set; }

        // Flag for overdue tracking
        public bool IsOverdue { get; set; }
    }
}
